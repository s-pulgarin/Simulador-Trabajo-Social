"""Sonidos nuevos de la Narrativa v3 (obra original, procedurales). No toca los sonidos ya aprobados.
Uso: python tools/generate_audio_v3.py
blip_1..3: pulsos suaves de texto (el tono por personaje se aplica con AudioSource.pitch)
phone_ringback: tono de llamada (≈3 s) ; phone_connect: clic de conexión ; phone_hangup: desconexión
notify_progress: aviso muy discreto de fin de conversación
"""
import os, sys
import numpy as np
sys.path.insert(0, os.path.dirname(__file__))
import generate_audio as g

SR = g.SR


def blip(freq, seconds=0.045):
    t = np.arange(int(seconds * SR)) / SR
    x = (np.sin(2 * np.pi * freq * t) + 0.25 * np.sin(2 * np.pi * freq * 2 * t)) * g.env(t.size, 0.006, 0.03)
    return g.normalize(g.lowpass(x, 2400), 0.22)


def ringback():
    def burst(seconds):
        t = np.arange(int(seconds * SR)) / SR
        x = (np.sin(2 * np.pi * 425 * t) + 0.35 * np.sin(2 * np.pi * 850 * t)) * g.env(t.size, 0.04, 0.06)
        return x
    gap = np.zeros(int(0.7 * SR))
    x = np.concatenate([burst(1.1), gap, burst(1.1), np.zeros(int(0.15 * SR))])
    return g.normalize(g.lowpass(x, 3000), 0.22)


def connect():
    click = g.lowpass(g.noise(0.03), 1800) * np.exp(-np.arange(int(0.03 * SR)) / SR * 90)
    tail = g.tone(520, 0.12, 22) * 0.35
    x = np.concatenate([click, np.zeros(int(0.03 * SR)), tail])
    return g.normalize(x, 0.32)


def hangup():
    a = g.tone(440, 0.14, 16)
    b = g.tone(330, 0.2, 14)
    click = g.lowpass(g.noise(0.03), 1200) * np.exp(-np.arange(int(0.03 * SR)) / SR * 80)
    x = np.concatenate([a * 0.7, b * 0.6, np.zeros(int(0.03 * SR)), click * 0.6])
    return g.normalize(x, 0.28)


def notify_progress():
    return g.normalize(g.tone(660, 0.5, 11) + 0.4 * g.tone(990, 0.5, 14), 0.16)


if __name__ == "__main__":
    for i, f in enumerate([420, 480, 540]):
        g.save("blip_%d" % (i + 1), blip(f))
    g.save("phone_ringback", ringback())
    g.save("phone_connect", connect())
    g.save("phone_hangup", hangup())
    g.save("notify_progress", notify_progress())
    print("ok")
