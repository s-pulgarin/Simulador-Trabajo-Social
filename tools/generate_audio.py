"""Genera los sonidos del juego de forma procedural (obra original del proyecto, sin recursos de terceros).

Uso: python tools/generate_audio.py   -> escribe WAV mono 22.05 kHz en Assets/_Game/Resources/Audio
Todos los sonidos son discretos: ruido filtrado, tonos suaves y envolventes cortas. Sin voces ni música.
"""
import os
import wave
import numpy as np

SR = 22050
OUT = os.path.join(os.path.dirname(__file__), "..", "Assets", "_Game", "Resources", "Audio")
rng = np.random.default_rng(20261203)


def lowpass(x, cutoff):
    # filtro de un polo, repetido para pendiente más suave
    a = np.exp(-2 * np.pi * cutoff / SR)
    y = np.zeros_like(x)
    acc = 0.0
    for i, v in enumerate(x):
        acc = (1 - a) * v + a * acc
        y[i] = acc
    return y


def highpass(x, cutoff):
    return x - lowpass(x, cutoff)


def noise(seconds):
    return rng.standard_normal(int(seconds * SR))


def env(n, attack, release):
    e = np.ones(n)
    a = max(1, int(attack * SR))
    r = max(1, int(release * SR))
    e[:a] = np.linspace(0, 1, a)
    e[-r:] = np.minimum(e[-r:], np.linspace(1, 0, r))
    return e


def tone(freq, seconds, decay=6.0):
    t = np.arange(int(seconds * SR)) / SR
    return np.sin(2 * np.pi * freq * t) * np.exp(-decay * t)


def loop_safe(x, fade=1.5):
    n = int(fade * SR)
    head, tail = x[:n].copy(), x[-n:].copy()
    ramp = np.linspace(0, 1, n)
    x = x[:-n].copy()
    x[:n] = head * ramp + tail * (1 - ramp)
    return x


def normalize(x, peak):
    return x / (np.max(np.abs(x)) + 1e-9) * peak


def save(name, x):
    os.makedirs(OUT, exist_ok=True)
    data = (np.clip(x, -1, 1) * 32767).astype(np.int16)
    with wave.open(os.path.join(OUT, name + ".wav"), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(SR)
        f.writeframes(data.tobytes())


def ambience_hospital():
    seconds = 24
    n = int(seconds * SR)
    t = np.arange(n) / SR
    air = lowpass(noise(seconds), 380) * 0.9
    air += lowpass(noise(seconds), 90) * 2.2
    hum = 0.05 * np.sin(2 * np.pi * 100 * t) + 0.025 * np.sin(2 * np.pi * 200 * t)
    hum *= 1 + 0.2 * np.sin(2 * np.pi * 0.11 * t)
    x = air + hum
    # monitor lejano: pitido muy suave y espaciado
    for start in (5.5, 14.0, 21.0):
        i = int(start * SR)
        beep = tone(960, 0.18, 14) * 0.035
        x[i:i + beep.size] += lowpass(beep, 2500)
    return normalize(loop_safe(x), 0.22)


def ambience_home():
    seconds = 24
    n = int(seconds * SR)
    t = np.arange(n) / SR
    room = lowpass(noise(seconds), 160) * 1.6
    wind = lowpass(noise(seconds), 650) * (0.35 + 0.25 * np.sin(2 * np.pi * 0.07 * t) ** 2)
    x = room + wind
    # pájaros y tráfico muy lejanos
    for start, f0 in ((4.0, 3100), (4.35, 3400), (13.2, 2800), (13.5, 3300), (19.0, 3000)):
        i = int(start * SR)
        m = int(0.11 * SR)
        tt = np.arange(m) / SR
        chirp = np.sin(2 * np.pi * (f0 + 600 * tt / 0.11) * tt) * np.exp(-18 * tt) * 0.012
        x[i:i + m] += chirp
    car = lowpass(noise(5), 420) * np.sin(np.linspace(0, np.pi, int(5 * SR))) ** 2 * 0.25
    i = int(8 * SR)
    x[i:i + car.size] += car
    return normalize(loop_safe(x), 0.2)


def footstep(seed_pitch):
    n = int(0.22 * SR)
    thud = lowpass(noise(0.22), 260 + seed_pitch * 60) * np.exp(-np.arange(n) / SR * 28)
    tick = highpass(lowpass(noise(0.22), 2200), 500) * np.exp(-np.arange(n) / SR * 90) * 0.35
    return normalize(thud + tick, 0.5)


def ui_click():
    n = int(0.05 * SR)
    x = tone(1500, 0.05, 70) * 0.6 + highpass(noise(0.05), 1500) * np.exp(-np.arange(n) / SR * 120) * 0.08
    return normalize(x, 0.35)


def ui_confirm():
    x = np.concatenate([tone(660, 0.12, 22), tone(880, 0.2, 14)])
    return normalize(x, 0.3)


def paper(rising):
    seconds = 0.38
    n = int(seconds * SR)
    x = highpass(lowpass(noise(seconds), 5000), 900)
    x *= (np.abs(np.sin(np.linspace(0, 9 * np.pi, n))) ** 0.6) * env(n, 0.03, 0.2)
    if not rising:
        x = x[::-1] * 0.8
    return normalize(x, 0.3)


def chime(freqs, decay):
    parts = []
    for i, f in enumerate(freqs):
        part = tone(f, 0.9, decay) * (0.8 ** i)
        pad = np.zeros(int(0.13 * SR) * i)
        parts.append(np.concatenate([pad, part]))
    n = max(p.size for p in parts)
    x = np.zeros(n)
    for p in parts:
        x[:p.size] += p
    return normalize(x, 0.3)


def phone_ring():
    t = np.arange(int(0.9 * SR)) / SR
    burst = (np.sin(2 * np.pi * 440 * t) + np.sin(2 * np.pi * 480 * t)) * 0.5
    burst *= np.sin(2 * np.pi * 20 * t) ** 2 * env(t.size, 0.02, 0.05)
    gap = np.zeros(int(0.5 * SR))
    return normalize(np.concatenate([burst, gap, burst, gap]), 0.28)


def phone_pickup():
    x = np.concatenate([lowpass(noise(0.05), 900) * 1.0, np.zeros(int(0.04 * SR)),
                        lowpass(noise(0.04), 1400) * 0.7])
    return normalize(x, 0.4)


def interact():
    n = int(0.16 * SR)
    x = lowpass(noise(0.16), 420) * np.exp(-np.arange(n) / SR * 24) + tone(230, 0.16, 26) * 0.4
    return normalize(x, 0.4)


def transition():
    seconds = 1.0
    n = int(seconds * SR)
    x = lowpass(noise(seconds), 700) * np.sin(np.linspace(0, np.pi, n)) ** 2
    return normalize(x, 0.22)


if __name__ == "__main__":
    save("amb_hospital", ambience_hospital())
    save("amb_home", ambience_home())
    for i in range(4):
        save("step_%d" % (i + 1), footstep(i))
    save("ui_click", ui_click())
    save("ui_confirm", ui_confirm())
    save("doc_open", paper(True))
    save("doc_close", paper(False))
    save("notify", chime([784, 988], 9))
    save("event", chime([523, 659, 784], 6))
    save("phone_ring", phone_ring())
    save("phone_pickup", phone_pickup())
    save("interact", interact())
    save("transition", transition())
    print("ok")
