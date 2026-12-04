using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrabajoSocial.Editor.Art
{
    public static class HospitalArtPose
    {
        public static bool VerboseDiagnostics { get; set; } = true;

        public static Vector3 FaceForward(GameObject model)
        {
            var head = FindBone(model.transform, "Head");
            var eyes = model.GetComponentsInChildren<Transform>(true)
                .Where(item => item.name.IndexOf("Eye", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    item.GetComponent<Renderer>() != null).ToArray();
            if (head == null || eyes.Length == 0)
            {
                Debug.LogWarning(model.name + ": no se puede medir el forward facial; se usa el eje del modelo.");
                return model.transform.forward;
            }
            var center = eyes.Aggregate(Vector3.zero, (sum, eye) => sum + eye.position) / eyes.Length;
            var direction = center - head.position;
            direction.y = 0f;
            return direction.normalized;
        }

        public static float BedMargin(Bounds body, Bounds bed)
        {
            return Mathf.Min(body.min.x - bed.min.x, bed.max.x - body.max.x,
                body.min.z - bed.min.z, bed.max.z - body.max.z);
        }

        public static Bounds PosedBounds(GameObject model)
        {
            var result = new Bounds();
            var first = true;
            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer is SkinnedMeshRenderer skin)
                {
                    var mesh = new Mesh();
                    try
                    {
                        skin.BakeMesh(mesh);
                        foreach (var vertex in mesh.vertices)
                        {
                            var point = skin.transform.TransformPoint(vertex);
                            if (first)
                            {
                                result = new Bounds(point, Vector3.zero);
                                first = false;
                            }
                            result.Encapsulate(point);
                        }
                    }
                    finally
                    {
                        UnityEngine.Object.DestroyImmediate(mesh);
                    }
                }
                else
                {
                    if (first)
                    {
                        result = renderer.bounds;
                        first = false;
                    }
                    result.Encapsulate(renderer.bounds);
                }
            }
            return result;
        }

        // Validador estricto para fixtures de bounds; el compositor usa apoyos óseos y diagnóstico.
        public static void ValidateBedBounds(Bounds body, Bounds bed, float mattress)
        {
            if (BedMargin(body, bed) < 0.0199f ||
                body.min.y < mattress + HospitalArtRules.ElenaSupportMinimum - 0.0001f)
            {
                throw new InvalidOperationException("Elena: cuerpo/pies fuera de cama o bajo colchón. " +
                    "Cuerpo=" + body + "; cama=" + bed + "; colchón=" + mattress);
            }
        }

        public static void FitOnBed(GameObject model, GameObject bed, float mattress)
        {
            var body = PosedBounds(model);
            var limits = HospitalArtGeometry.Bounds(bed);
            const float margin = 0.02f;
            if (body.size.x > limits.size.x - margin * 2f || body.size.z > limits.size.z - margin * 2f)
            {
                Debug.LogWarning("Elena: pose demasiado ancha/larga; se centra la mejor aproximación.");
            }
            model.transform.position += new Vector3(
                CenterOffset(body.min.x, body.max.x, limits.min.x, limits.max.x),
                Mathf.Max(0f, mattress + 0.01f - body.min.y),
                CenterOffset(body.min.z, body.max.z, limits.min.z, limits.max.z));
        }

        // N3: radios en metros de mundo; la ropa no determina los apoyos.
        public static Vector3[] SupportPoints(GameObject model)
        {
            Vector3 Point(string name, float radius)
            {
                var bone = FindBone(model.transform, name);
                return bone == null ? Vector3.positiveInfinity : bone.position - Vector3.up * radius;
            }
            // La base lumbar comparte el apoyo pélvico; el pecho elevado no apoya en el plano horizontal.
            var points = new List<Vector3>
            {
                Point("Hips", 0.06f),
                (Point("Hips", 0.08f) + Point("Spine", 0.08f)) * 0.5f
            };
            foreach (var side in new[] { "Left", "Right" })
            {
                // Hodaart: el hueso del tobillo queda ~0.12 m sobre la suela del zapato.
                points.Add((Point(side + "Leg", 0.095f) + Point(side + "Foot", 0.095f)) * 0.5f);
                points.Add(Point(side + "Foot", 0.135f));
            }
            return points.ToArray();
        }

        static readonly string[] SupportNames =
        {
            "gluteos", "lumbar", "LeftCalf", "LeftHeel", "RightCalf", "RightHeel"
        };

        // Sobre regazo/abdomen: sin cota superior de contacto con el colchón.
        public static Vector3[] LapPoints(GameObject model)
        {
            return new[] { "LeftHand", "LeftForeArm", "RightHand", "RightForeArm" }.Select(name =>
            {
                var bone = FindBone(model.transform, name);
                return bone == null ? Vector3.positiveInfinity : bone.position - Vector3.up * 0.04f;
            }).ToArray();
        }

        public static float[] LegSupportHeights(GameObject model, float mattress)
        {
            var points = SupportPoints(model);
            return new[] { points[2].y - mattress, points[3].y - mattress,
                points[4].y - mattress, points[5].y - mattress };
        }

        public static float SupportViolation(float height)
        {
            return float.IsNaN(height) || float.IsInfinity(height) ? 1f :
                Mathf.Max(0f, HospitalArtRules.ElenaSupportMinimum - height,
                    height - HospitalArtRules.ElenaSupportMaximum);
        }

        public static float LapViolation(float height)
        {
            return float.IsNaN(height) || float.IsInfinity(height) ? 1f :
                Mathf.Max(0f, HospitalArtRules.ElenaSupportMinimum - height);
        }

        static float SquaredViolation(float violation)
        {
            return Mathf.Pow(Mathf.Max(0f, violation - HospitalArtRules.ElenaPoseTolerance), 2f);
        }

        static float PointViolation(Vector3 point, Bounds bed, float mattress, bool lap)
        {
            if (!Finite(point))
            {
                return 1f;
            }
            var vertical = lap ? LapViolation(point.y - mattress) : SupportViolation(point.y - mattress);
            var margin = BedMargin(new Bounds(point, new Vector3(0.08f, 0f, 0.08f)), bed);
            return SquaredViolation(vertical) + SquaredViolation(HospitalArtRules.ElenaBedMargin - margin);
        }

        // Búsqueda, aviso y pruebas comparten tolerancia por restricción, nunca por suma de errores.
        public static float BedPoseViolation(GameObject model, Bounds bed, float mattress,
            HospitalArtFootMesh footMesh = null)
        {
            var hips = FindBone(model.transform, "Hips");
            if (hips == null)
            {
                return 1f;
            }
            var height = hips.position.y - mattress;
            var score = SquaredViolation(Mathf.Max(HospitalArtRules.ElenaPelvisMinimum - height,
                height - HospitalArtRules.ElenaPelvisMaximum));
            score += SquaredViolation(HospitalArtRules.ElenaBedMargin - BedMargin(PosedBounds(model), bed));
            score += SupportPoints(model).Sum(point => PointViolation(point, bed, mattress, false));
            score += LapPoints(model).Sum(point => PointViolation(point, bed, mattress, true));
            var feet = (footMesh ?? new HospitalArtFootMesh(model)).MinimumHeights();
            score += SquaredViolation(HospitalArtFootMesh.Violation(feet.x, mattress));
            score += SquaredViolation(HospitalArtFootMesh.Violation(feet.y, mattress));
            return score;
        }

        static bool Finite(Vector3 point)
        {
            return !float.IsNaN(point.x) && !float.IsInfinity(point.x) &&
                !float.IsNaN(point.y) && !float.IsInfinity(point.y) &&
                !float.IsNaN(point.z) && !float.IsInfinity(point.z);
        }

        static float CenterOffset(float min, float max, float bedMin, float bedMax)
        {
            if (max - min > bedMax - bedMin - 0.04f)
            {
                return (bedMin + bedMax - min - max) * 0.5f;
            }
            return Mathf.Clamp((min + max) * 0.5f, bedMin + (max - min) * 0.5f + 0.02f,
                bedMax - (max - min) * 0.5f - 0.02f) - (min + max) * 0.5f;
        }

        public static void LogDiagnostics(GameObject model, Bounds bed, float mattress,
            string summary, bool warning)
        {
            if (!warning && !VerboseDiagnostics)
            {
                return;
            }
            var names = new List<string> { "Hips", "Spine2", "Head" };
            foreach (var side in new[] { "Left", "Right" })
            {
                names.AddRange(new[] { "Arm", "ForeArm", "Hand", "UpLeg", "Leg", "Foot", "ToeBase" }
                    .Select(name => side + name));
            }
            var log = new System.Text.StringBuilder("Elena N3: ").AppendLine(summary);
            log.AppendLine("hueso | posicion mundial | y | y-colchon");
            var minimum = float.PositiveInfinity;
            var minimumBone = "ausente";
            foreach (var name in names)
            {
                var bone = FindBone(model.transform, name);
                if (bone == null)
                {
                    log.AppendLine(name + " | ausente");
                    continue;
                }
                log.AppendLine(name + " | " + bone.position.ToString("F3") + " | " +
                    bone.position.y.ToString("F3") + " | " + (bone.position.y - mattress).ToString("F3"));
                if (bone.position.y < minimum)
                {
                    minimum = bone.position.y;
                    minimumBone = name;
                }
            }
            log.AppendLine("Minimo oseo=" + minimumBone + ": " + minimum.ToString("F3") +
                "; relativo=" + (minimum - mattress).ToString("F3"));
            var points = SupportPoints(model).Concat(LapPoints(model)).ToArray();
            var labels = SupportNames.Concat(new[]
            {
                "LeftHand", "LeftElbow", "RightHand", "RightElbow"
            }).ToArray();
            for (var index = 0; index < points.Length; index++)
            {
                var height = points[index].y - mattress;
                var horizontal = Finite(points[index]) ? BedMargin(new Bounds(points[index],
                    new Vector3(0.08f, 0f, 0.08f)), bed) : float.NegativeInfinity;
                log.AppendLine(labels[index] + " | y-colchon=" + height.ToString("F3") +
                    " | violacion vertical=" + (index < SupportNames.Length ?
                        SupportViolation(height) : LapViolation(height)).ToString("F3") +
                    " | violacion margen=" + Mathf.Max(0f, 0.02f - horizontal).ToString("F3"));
            }
            log.AppendLine("Cama min=" + bed.min.ToString("F3") + "; max=" + bed.max.ToString("F3") +
                "; colchon=" + mattress.ToString("F3") + "; margen=0.020; apoyos=-0.010..0.060; brazos>=-0.010");
            var body = PosedBounds(model);
            log.AppendLine("Malla min.y=" + body.min.y.ToString("F3") + "; violacion margen cuerpo=" +
                Mathf.Max(0f, 0.02f - BedMargin(body, bed)).ToString("F3"));
            if (warning)
            {
                Debug.LogWarning("Mejor aproximación. " + log);
            }
            else
            {
                Debug.Log(log.ToString());
            }
        }

        public static bool TryPelvisHeight(float bodyMinimum, float[] supports, float currentPelvis,
            float mattress, out float height)
        {
            var lower = Mathf.Max(HospitalArtRules.ElenaPelvisMinimum,
                currentPelvis + mattress + HospitalArtRules.ElenaSupportMinimum + 0.001f - bodyMinimum);
            var upper = HospitalArtRules.ElenaPelvisMaximum;
            foreach (var support in supports)
            {
                if (float.IsNaN(support) || float.IsInfinity(support))
                {
                    height = 0f;
                    return false;
                }
                lower = Mathf.Max(lower, currentPelvis + HospitalArtRules.ElenaSupportMinimum + 0.001f - support);
                upper = Mathf.Min(upper, currentPelvis + HospitalArtRules.ElenaSupportMaximum - 0.001f - support);
            }
            height = lower <= upper ? Mathf.Clamp(0.1f, lower, upper) : lower;
            return lower <= upper;
        }

        public static Vector3 FitReclinedOnBed(GameObject model, GameObject bed, float mattress,
            Vector3 seat, Action<float, float, float, float, float, float, float> pose)
        {
            var hips = FindBone(model.transform, "Hips");
            var limits = HospitalArtGeometry.Bounds(bed);
            if (hips == null)
            {
                Debug.LogWarning("Elena N3: falta Hips; se conserva la pose disponible.");
                LogDiagnostics(model, limits, mattress, "rig incompleto", false);
                return Vector3.zero;
            }
            var bones = model.GetComponentsInChildren<Transform>(true);
            var rotations = bones.Select(bone => bone.localRotation).ToArray();
            var origin = model.transform.position;
            var footMesh = new HospitalArtFootMesh(model);
            var grids = new[]
            {
                new[] { 0f, 15f, 27.5f, 40f, 55f, 70f },
                new[] { 6f, 10f, 14f, 18f, 2f, -2f, -6f, -10f, -14f, -18f, -24f },
                new[] { 7.5f, 5f, 10f },
                new[] { 0f, -5f, 5f, -10f, 10f },
                new[] { HospitalArtRules.ElenaTrunkAngle, 22f },
                new[] { 50f, 65f, 80f },
                new[] { 85f, 70f, 100f }
            };
            var bestScore = float.PositiveInfinity;
            var best = new[] { 0f, 2f, 7.5f, 0f, HospitalArtRules.ElenaTrunkAngle, 65f, 85f };
            var bestPosition = origin;

            float Evaluate(float[] values)
            {
                for (var index = 0; index < bones.Length; index++)
                {
                    bones[index].localRotation = rotations[index];
                }
                model.transform.position = origin;
                pose(values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
                model.transform.position += seat - hips.position;
                var body = PosedBounds(model);
                var supports = SupportPoints(model);
                var feet = footMesh.MinimumHeights();
                var lap = LapPoints(model);
                var footprint = body;
                foreach (var point in supports.Concat(lap).Where(Finite))
                {
                    footprint.Encapsulate(point - new Vector3(0.04f, 0f, 0.04f));
                    footprint.Encapsulate(point + new Vector3(0.04f, 0f, 0.04f));
                }
                var offset = new Vector3(CenterOffset(footprint.min.x, footprint.max.x,
                    limits.min.x, limits.max.x), 0f, CenterOffset(footprint.min.z, footprint.max.z,
                    limits.min.z, limits.max.z));
                // N3: minimización convexa de altura; pelvis limitada a +0.06..+0.18 m.
                var lower = HospitalArtRules.ElenaPelvisMinimum;
                var upper = HospitalArtRules.ElenaPelvisMaximum;
                float HeightScore(float height)
                {
                    var delta = mattress + height - hips.position.y;
                    return supports.Sum(point => SquaredViolation(SupportViolation(point.y + delta - mattress))) +
                        lap.Sum(point => SquaredViolation(LapViolation(point.y + delta - mattress))) +
                        SquaredViolation(HospitalArtFootMesh.Violation(feet.x + delta, mattress)) +
                        SquaredViolation(HospitalArtFootMesh.Violation(feet.y + delta, mattress));
                }
                for (var step = 0; step < 24; step++)
                {
                    var a = Mathf.Lerp(lower, upper, 1f / 3f);
                    var b = Mathf.Lerp(lower, upper, 2f / 3f);
                    if (HeightScore(a) <= HeightScore(b))
                    {
                        upper = b;
                    }
                    else
                    {
                        lower = a;
                    }
                }
                offset.y = mattress + (lower + upper) * 0.5f - hips.position.y;
                model.transform.position += offset;
                var score = BedPoseViolation(model, limits, mattress, footMesh);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = (float[])values.Clone();
                    bestPosition = model.transform.position;
                }
                return score;
            }

            // Seis semillas y descenso por coordenadas, sin producto cartesiano costoso.
            foreach (var tilt in new[] { 0f, 40f, 70f })
            {
                foreach (var trunk in grids[4])
                {
                    var current = new[] { tilt, 2f, 7.5f, 0f, trunk, 65f, 85f };
                    var score = Evaluate(current);
                    for (var pass = 0; pass < 3; pass++)
                    {
                        var improved = false;
                        for (var axis = 0; axis < grids.Length; axis++)
                        {
                            var chosen = current[axis];
                            foreach (var angle in grids[axis])
                            {
                                current[axis] = angle;
                                var candidate = Evaluate(current);
                                if (candidate < score)
                                {
                                    score = candidate;
                                    chosen = angle;
                                    improved = true;
                                }
                            }
                            current[axis] = chosen;
                        }
                        if (!improved || bestScore == 0f)
                        {
                            break;
                        }
                    }
                }
            }
            for (var index = 0; index < bones.Length; index++)
            {
                bones[index].localRotation = rotations[index];
            }
            model.transform.position = origin;
            pose(best[0], best[1], best[2], best[3], best[4], best[5], best[6]);
            model.transform.position = bestPosition;
            var summary = "violacion cuadratica=" + bestScore.ToString("F6") +
                "; pelvis/muslo/rodilla/tobillo/tronco/hombro/codo=" +
                string.Join("/", best.Select(value => value.ToString("F1")));
            LogDiagnostics(model, limits, mattress, summary, BedPoseViolation(model, limits, mattress) > 0f);
            return new Vector3(best[1], best[2], best[3]);
        }

        public static Vector3 LegDirection(float elevation)
        {
            var radians = elevation * Mathf.Deg2Rad;
            return new Vector3(0f, -Mathf.Cos(radians), Mathf.Sin(radians));
        }

        public static Transform FindBone(Transform root, string name)
        {
            return root.GetComponentsInChildren<Transform>(true).FirstOrDefault(candidate =>
            {
                var actual = candidate.name;
                var separator = actual.LastIndexOf(':');
                return string.Equals(actual.Substring(separator + 1), name, StringComparison.OrdinalIgnoreCase);
            });
        }

        public static float MattressHeight(GameObject bed)
        {
            return SupportHeight(bed, 0.35f, HospitalArtGeometry.Bounds(bed).size.y - 0.15f, 0.53f);
        }

        public static float SupportHeight(GameObject bed, float minimum, float maximum, float fallback)
        {
            var bounds = HospitalArtGeometry.Bounds(bed);
            var areas = new Dictionary<int, float>();
            foreach (var filter in bed.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (mesh == null)
                {
                    continue;
                }
                // MeshUtility permite leer la malla importada sin modificar su importador.
                var vertices = UnityEditor.MeshUtility.AcquireReadOnlyMeshData(mesh);
                try
                {
                    var data = vertices[0];
                    using (var positions = new Unity.Collections.NativeArray<Vector3>(data.vertexCount,
                        Unity.Collections.Allocator.Temp))
                    {
                        data.GetVertices(positions);
                        for (var submesh = 0; submesh < data.subMeshCount; submesh++)
                        {
                            var sub = data.GetSubMesh(submesh);
                            if (sub.topology != MeshTopology.Triangles)
                            {
                                continue;
                            }
                            using (var indices = new Unity.Collections.NativeArray<int>(sub.indexCount,
                                Unity.Collections.Allocator.Temp))
                            {
                                data.GetIndices(indices, submesh);
                                for (var index = 0; index < indices.Length; index += 3)
                                {
                                    var a = filter.transform.TransformPoint(positions[indices[index]]);
                                    var b = filter.transform.TransformPoint(positions[indices[index + 1]]);
                                    var c = filter.transform.TransformPoint(positions[indices[index + 2]]);
                                    var center = (a + b + c) / 3f;
                                    var cross = Vector3.Cross(b - a, c - a);
                                    if (cross.normalized.y < 0.98f ||
                                        center.y < bounds.min.y + minimum || center.y > bounds.min.y + maximum)
                                    {
                                        continue;
                                    }
                                    var key = Mathf.RoundToInt(center.y * 100f);
                                    areas.TryGetValue(key, out var area);
                                    areas[key] = area + cross.magnitude * 0.5f;
                                }
                            }
                        }
                    }
                }
                finally
                {
                    vertices.Dispose();
                }
            }
            if (areas.Count == 0)
            {
                Debug.LogWarning(bed.name + ": apoyo sin muestras; altura estimada=" + fallback);
                return bounds.min.y + fallback;
            }
            return areas.OrderByDescending(pair => pair.Value)
                .ThenByDescending(pair => pair.Key).First().Key / 100f;
        }

        public static void SeatOnChair(GameObject model, GameObject chair, Vector3 position, float yaw)
        {
            var height = SupportHeight(chair, 0.3f, 0.6f, 0.43f);
            PoseOnChair(model, new Vector3(position.x, height + 0.06f, position.z), position.y, yaw);
            var hips = FindBone(model.transform, "Hips");
            var bounds = HospitalArtGeometry.Bounds(chair);
            if (!bounds.Contains(new Vector3(hips.position.x, bounds.center.y, hips.position.z)))
                Debug.LogWarning(model.name + ": pelvis fuera del sillón.");
            foreach (var side in new[] { "Left", "Right" })
            {
                var thigh = FindBone(model.transform, side + "UpLeg");
                var knee = FindBone(model.transform, side + "Leg");
                var support = (thigh.position + knee.position) / 2f - Vector3.up * 0.05f;
                if (support.y < height - 0.02f)
                    Debug.LogWarning(model.name + ": muslo interpenetra asiento: " + side);
            }
            Debug.Log(model.name + ": pose sentada; asiento=" + height.ToString("F3") +
                "; pelvis=" + hips.position.ToString("F3") + "; frente=" + FaceForward(model).ToString("F3"));
        }

        public static void PoseOnChair(GameObject model, Vector3 pelvis, float floor, float yaw)
        {
            Transform Required(string name)
            {
                var bone = FindBone(model.transform, name);
                if (bone == null) throw new InvalidOperationException(model.name + ": falta hueso " + name);
                return bone;
            }
            void AimBone(Transform bone, Transform tip, Vector3 direction)
            {
                bone.rotation = Quaternion.FromToRotation(tip.position - bone.position, direction) * bone.rotation;
            }
            var forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            var hips = Required("Hips");
            var spine = Required("Spine");
            var chest = Required("Spine1");
            AimBone(hips, spine, Vector3.up);
            AimBone(spine, chest, Vector3.up);
            model.transform.position += pelvis - hips.position;
            foreach (var side in new[] { "Left", "Right" })
            {
                var thigh = Required(side + "UpLeg");
                var knee = Required(side + "Leg");
                var foot = Required(side + "Foot");
                var toes = Required(side + "ToeBase");
                var thighLength = Vector3.Distance(thigh.position, knee.position);
                var shinLength = Vector3.Distance(knee.position, foot.position);
                var rise = floor + 0.04f + shinLength - thigh.position.y;
                var sine = Mathf.Clamp(rise / thighLength, -0.25f, 0.25f);
                AimBone(thigh, knee, forward * Mathf.Sqrt(1f - sine * sine) + Vector3.up * sine);
                AimBone(knee, foot, Vector3.down);
                AimBone(foot, toes, forward);
                var arm = Required(side + "Arm");
                var elbow = Required(side + "ForeArm");
                var hand = Required(side + "Hand");
                var target = thigh.position + forward * thighLength * 0.65f + Vector3.up * 0.055f;
                var lateral = right * (side == "Left" ? -1f : 1f);
                PlaceHand(arm, elbow, hand, target, lateral);
                var kneeAngle = Vector3.Angle(thigh.position - knee.position, foot.position - knee.position);
                var sole = foot.position.y - 0.04f - floor;
                if (Mathf.Abs(sole) > 0.025f || Mathf.Abs(kneeAngle - 90f) > 16f)
                    Debug.LogWarning(model.name + ": revisar apoyo " + side + "; pie=" + sole +
                        "; rodilla=" + kneeAngle);
                Debug.Log(model.name + ": " + side + " pie/suelo=" + sole.ToString("F3") +
                    "; rodilla=" + kneeAngle.ToString("F1") + "; mano/regazo=" +
                    Vector3.Distance(hand.position, target).ToString("F3"));
            }
        }

        static void PlaceHand(Transform arm, Transform elbow, Transform hand, Vector3 target, Vector3 lateral)
        {
            var upper = Vector3.Distance(arm.position, elbow.position);
            var lower = Vector3.Distance(elbow.position, hand.position);
            var delta = target - arm.position;
            var distance = Mathf.Clamp(delta.magnitude, Mathf.Abs(upper - lower) + 0.001f,
                upper + lower - 0.001f);
            var direction = delta.normalized;
            var along = (upper * upper - lower * lower + distance * distance) / (2f * distance);
            var outward = Vector3.ProjectOnPlane(lateral, direction).normalized;
            var bend = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
            var elbowTarget = arm.position + direction * along + outward * bend;
            arm.rotation = Quaternion.FromToRotation(elbow.position - arm.position,
                elbowTarget - arm.position) * arm.rotation;
            elbow.rotation = Quaternion.FromToRotation(hand.position - elbow.position,
                target - elbow.position) * elbow.rotation;
        }
    }
}
