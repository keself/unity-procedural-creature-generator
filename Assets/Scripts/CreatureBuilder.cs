using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatureBuilder : MonoBehaviour
{
    public Material bodyMaterial;
    public int creatureSeed = 0;

    // the swappable body parts (at least 2 swappable parts with 3 variations REQUIRED!!)
    private int bodyType;
    private int wingType;
    private int headType;
    private int legType;

    // creature characteristics
    private float bodyLength;
    private float bodyThickness;
    private float neckLength;
    private float tailLength;
    private float legLength;
    private float wingSize;

    // leg stuff
    private int legCount;
    private float[] legPositions;

    // creature coloring
    private Color primaryColor;
    private Color secondaryColor;
    private Color featherColor;
    private Color dragonWingColorOne;
    private Color dragonWingColorTwo;

    //genreates the creature
    public void GenerateCreature() {
        Random.InitState(creatureSeed);

        // generated params
        GenerateParameters();

        // creating body parts
        CreateBody();
        CreateNeck();
        CreateHead();
        CreateTail();
        CreateLegs();
        CreateWings();

        // get creature baove ground
        float height = 0.4f;
        float lowest = height - legLength;
        transform.position += Vector3.up * Mathf.Abs(lowest);
    }

    // geerating the parameters
    void GenerateParameters() {
        // ranodmly choosing which body parts of the swappabels
        bodyType = Random.Range(0, 4);
        wingType = Random.Range(0, 3);
        headType = Random.Range(0, 3);
        legType = Random.Range(0, 3);

        // randomly chanigng size
        bodyLength = Random.Range(2f, 4f);
        bodyThickness = Random.Range(0.4f, 0.8f);
        neckLength = Random.Range(1f, 2.5f);
        tailLength = Random.Range(2f, 4f);
        legLength = Random.Range(0.8f, 1.5f);
        wingSize = Random.Range(1.2f, 2.0f);

        // colors
        // rgb 156, 58, 100 = 156/255, 58/2555, 100/255 = 0.6, 0.23, 0.39
        primaryColor = new Color(Random.Range(0.55f, 0.65f), Random.Range(0.2f, 0.3f), Random.Range(0.35f, 0.45f));
        // rgb 204, 155, 174 = 0.8, 0.6, 0.68
        secondaryColor = new Color(Random.Range(0.75f, 0.85f), Random.Range(0.55f, 0.65f), Random.Range(0.65f, 0.70f));
        // rgb 99, 14, 45 = 0.39, 0.055, 0.18
        featherColor = new Color(Random.Range(0.35f, 0.45f), Random.Range(0.0f, 0.1f), Random.Range(0.15f, 0.25f));
        // rgb 204, 155, 174 = 0.8, 0.6, 0.68
        dragonWingColorOne = new Color(Random.Range(0.75f, 0.85f), Random.Range(0.55f, 0.65f), Random.Range(0.65f, 0.7f));
        // rgb 153, 77, 77 = 0.6, 0.3, 0.3
        dragonWingColorTwo = new Color(Random.Range(0.5f, 0.7f), Random.Range(0.2f, 0.4f), Random.Range(0.2f, 0.4f));
    }


    // to swap between bodeis
    void CreateBody() {
        switch (bodyType) {
            case 0:
                CreateSpikyBody();
                break;
            case 1:
                CreateSeaCreatureBody();
                break;
            case 2:
                CreateFunkyBody();
                break;
            case 3:
                CreateLongBody();
                break;
        }
    }

    // creating a spiky body
    void CreateSpikyBody() {
        float heightAmplitude = Random.Range(0.15f, 0.35f);
        float baseHeight = 0.5f;

        // snake like
        Vector3[] controlPoints = new Vector3[] {
            new Vector3(0.0f, baseHeight, 0f),
            new Vector3(bodyLength * 0.15f, baseHeight + heightAmplitude, 0.0f),
            new Vector3(bodyLength * 0.35f, baseHeight - heightAmplitude * 0.5f, 0f),
            new Vector3(bodyLength * 0.5f, baseHeight + heightAmplitude * 0.8f, 0.0f),
            new Vector3(bodyLength * 0.7f, baseHeight - heightAmplitude * 0.3f, 0f),
            new Vector3(bodyLength * 0.85f, baseHeight + heightAmplitude * 0.5f, 0.0f),
            new Vector3(bodyLength, baseHeight - heightAmplitude * 0.5f, 0f)
        };

        GameObject body = CreateCatmullBezierTube(controlPoints, bodyThickness, 16, 30);
        body.name = "body";
        body.transform.SetParent(transform);
        body.transform.localPosition = Vector3.zero;
        ApplyMaterial(body, primaryColor);

        // so its not hollow
        Vector3 start = controlPoints[0];
        Vector3 end = controlPoints[controlPoints.Length - 1];

        GameObject startCap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        startCap.transform.SetParent(body.transform);
        startCap.transform.localPosition = start;
        startCap.transform.localScale = Vector3.one * (bodyThickness * 2f);
        ApplyMaterial(startCap, primaryColor);

        GameObject endCap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        endCap.transform.SetParent(body.transform);
        endCap.transform.localPosition = end;
        endCap.transform.localScale = Vector3.one * (bodyThickness * 2f);
        ApplyMaterial(endCap, primaryColor);

        // adding psikes
        AddBodySpikes(controlPoints, 8);

        legCount = 8;
        legPositions = new float[] {
            0.15f,
            0.35f,
            0.55f,
            0.75f
        };
    }

    // creating a body with sideways arches like a sea creature
    void CreateSeaCreatureBody() {
        float length = bodyLength * Random.Range(0.6f, 0.8f);
        float thickness = bodyThickness * 0.6f;

        Vector3[] controlPoints = new Vector3[] {
            new Vector3(0, 0.5f, 0),
            new Vector3(length * 0.12f, 0.5f, 0.3f),
            new Vector3(length * 0.25f, 0.5f, -0.3f),
            new Vector3(length * 0.38f, 0.5f, 0.25f),
            new Vector3(length * 0.55f, 0.5f, -0.25f),
            new Vector3(length * 0.7f, 0.5f, 0.15f),
            new Vector3(length * 0.85f, 0.5f, -0.1f),
        };

        GameObject body = CreateCatmullBezierTube(controlPoints, thickness, 16, 35);
        body.name = "body";
        body.transform.SetParent(transform);
        body.transform.localPosition = Vector3.zero;
        ApplyMaterial(body, primaryColor);

        // adding end things so not hollow
        Vector3 start = controlPoints[0];
        Vector3 end = controlPoints[controlPoints.Length - 1];

        GameObject startCap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        startCap.transform.SetParent(body.transform);
        startCap.transform.localPosition = start;
        startCap.transform.localScale = Vector3.one * (thickness * 2.0f);
        ApplyMaterial(startCap, primaryColor);

        GameObject endCap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        endCap.transform.SetParent(body.transform);
        endCap.transform.localPosition = end;
        endCap.transform.localScale = Vector3.one * (thickness * 2.0f);
        ApplyMaterial(endCap, primaryColor);

        legCount = 4;
        legPositions = new float[] {
            0.25f,
            0.75f
        };

        bodyLength = length;
        //bodyThickness = thickness;
    }

    //creating a weird looking body
    void CreateFunkyBody() {
        // making the diff parts
        float segmentSpacing = bodyLength * 0.1f;
        float frontLength = bodyLength * 0.4f;
        float backLength = bodyLength * 0.5f;

        float frontRadius = bodyThickness * 0.8f;
        float backRadius = bodyThickness * 1.0f;
        float middleRadius = bodyThickness * 0.4f;

        // postions
        float frontX = frontRadius;
        float backX = frontX + frontRadius + segmentSpacing + backRadius;

        // front section
        GameObject front = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        front.name = "front";
        front.transform.SetParent(transform);
        front.transform.localPosition = new Vector3(frontX, 0.5f, 0);
        front.transform.localScale = new Vector3(frontRadius * 2.0f, frontRadius * 1.5f, frontRadius * 2.0f);
        ApplyMaterial(front, primaryColor);

        //back section
        GameObject back = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        back.name = "bacl";
        back.transform.SetParent(transform);
        back.transform.localPosition = new Vector3(backX, 0.45f, 0);
        back.transform.localScale = new Vector3(backRadius * 2.0f, backRadius * 1.8f, backRadius * 1.8f);
        ApplyMaterial(back, primaryColor);

        // middle section
        float middleStart = frontX - frontRadius * 0.3f;
        float middleEnd = backX + backRadius * 0.3f;

        Vector3[] middlePoints = new Vector3[] {
            new Vector3(middleStart, 0.5f, 0),
            new Vector3((frontX + backX) * 0.5f - frontRadius * 0.2f, 0.52f, 0),
            new Vector3((frontX + backX) * 0.5f + backRadius * 0.2f, 0.48f, 0),
            new Vector3(middleEnd, 0.45f, 0f)
        };

        GameObject middle = CreateBezierTube(middlePoints, middleRadius, 12, 16);
        middle.name = "middle";
        middle.transform.SetParent(transform);
        middle.transform.localPosition = Vector3.zero;
        ApplyMaterial(middle, primaryColor);

        legCount = 6;
        legPositions = new float[] {
            (frontX - frontRadius * 0.5f) / (backX + backRadius),
            0.5f,
            (backX - backRadius * 0.5f) / (backX + backRadius)
        };

        bodyLength = backX + backRadius;
    }



    void CreateLongBody() {
        float longLength = bodyLength * Random.Range(1.5f, 2.5f);

        Vector3[] controlPoints = new Vector3[] {
            new Vector3(0, 0.5f, 0),
            new Vector3(longLength * 0.1f, 0.75f, 0),
            new Vector3(longLength * 0.2f, 0.45f, 0),
            new Vector3(longLength * 0.32f, 0.8f, 0),
            new Vector3(longLength * 0.45f, 0.4f, 0),
            new Vector3(longLength * 0.58f, 0.75f, 0),
            new Vector3(longLength * 0.7f, 0.48f, 0),
            new Vector3(longLength * 0.85f, 0.65f, 0),
            new Vector3(longLength, 0.45f, 0)
        };

        GameObject body = CreateCatmullBezierTube(controlPoints, bodyThickness * 0.9f, 16, 40);
        body.name = "bosy";
        body.transform.SetParent(transform);
        body.transform.localPosition = Vector3.zero;
        ApplyMaterial(body, primaryColor);

        // adding end thigns so not hollow
        GameObject startCap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        startCap.transform.SetParent(body.transform);
        startCap.transform.localPosition = controlPoints[0];
        startCap.transform.localScale = Vector3.one * (bodyThickness * 1.8f);
        ApplyMaterial(startCap, primaryColor);

        GameObject endCap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        endCap.transform.SetParent(body.transform);
        endCap.transform.localPosition = controlPoints[controlPoints.Length - 1];
        endCap.transform.localScale = Vector3.one * (bodyThickness * 1.8f);
        ApplyMaterial(endCap, primaryColor);

        // adding spikes
        AddBodySpikes(controlPoints, 14);

        int totalLegs = Random.Range(10, 15);
        if (totalLegs % 2 == 1) {
            totalLegs++;
        }
        legCount = totalLegs;

        legPositions = new float[legCount / 2];
        for (int m = 0; m < legCount / 2; m++)
        {
            legPositions[m] = 0.1f + (0.8f / (legCount / 2 - 1)) * m;
        }

        bodyLength = longLength;
    }

    // adding spikes on the body
    void AddBodySpikes(Vector3[] controlPoints, int spikeCount) {
        for (int i = 0; i < spikeCount; i++) {
            float pos = (i + 1) / (float)(spikeCount + 1);

            Vector3 spikeSpine;
            Vector3 tangent;

            if (controlPoints.Length == 4)
            {
                spikeSpine = EvaluateCubicBezier(controlPoints, pos);
                tangent = EvaluateCubicBezierDerivative(controlPoints, pos).normalized;
            }
            else {
                float scaled = pos * (controlPoints.Length - 1);
                int index = Mathf.Min((int)scaled, controlPoints.Length - 2);
                float local = scaled - index;

                spikeSpine = Vector3.Lerp(controlPoints[index], controlPoints[index + 1], local);

                Vector3 prev = Vector3.zero;
                if (index > 0) {
                    prev = controlPoints[index - 1];
                } else {
                    prev = controlPoints[index];
                }

                Vector3 next = Vector3.zero;
                if (index < controlPoints.Length - 2) {
                    next = controlPoints[index + 2];
                } else {
                    next = controlPoints[index + 1];
                }
                tangent = (next - prev).normalized;
            }

            Vector3 up = Vector3.up;
            if (Mathf.Abs(Vector3.Dot(tangent, up)) > 0.99f) {
                up = Vector3.right;
            }
            Vector3 right = Vector3.Cross(tangent, up).normalized;
            up = Vector3.Cross(right, tangent).normalized;

            // so psike is on body
            float offset = bodyThickness * 0.9f;
            Vector3 spikePos = spikeSpine + up * offset;

            // making the spike
            float spikeRadius = bodyThickness * 0.15f;
            float spikeHeight = bodyLength * Random.Range(0.1f, 0.2f);
            //GameObject spike = CreateCone(0.06f, Random.Range(0.15f, 0.25f), 6);
            GameObject spike = CreateCone(spikeRadius, spikeHeight, 6);
            spike.name = "spike";
            spike.transform.SetParent(transform);
            spike.transform.localPosition = spikePos;

            spike.transform.localRotation = Quaternion.LookRotation(up) * Quaternion.Euler(90.0f, 0f, 0f);
            ApplyMaterial(spike, secondaryColor);
        }
    }

    // making leg connection prettier
    void AddLegJoint(Vector3 position) {
        GameObject joint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        joint.name = "leg_joint";
        joint.transform.SetParent(transform);
        joint.transform.localPosition = position;
        joint.transform.localScale = Vector3.one * bodyThickness * 0.7f;
        ApplyMaterial(joint, primaryColor);
    }

    // making neck
    void CreateNeck() {
        Vector3 frontOfBody = new Vector3(0, 0.5f, 0);

        // adding segment details
        int segmentCount = 4;
        float segmentLength = neckLength / segmentCount;

        for (int i = 0; i < segmentCount; i++) {
            float startPos = i / (float)segmentCount;
            float endPos = (i + 1) / (float)segmentCount;

            Vector3 segStart = frontOfBody + new Vector3(-segmentLength * i, 0.05f * i, 0);
            Vector3 segEnd = frontOfBody + new Vector3(-segmentLength * (i + 1), 0.05f * (i + 1), 0);

            Vector3[] segPoints = new Vector3[] {
                segStart,
                Vector3.Lerp(segStart, segEnd, 0.3f) + new Vector3(0, 0.1f, 0),
                Vector3.Lerp(segStart, segEnd, 0.7f) + new Vector3(0, 0.1f, 0),
                segEnd
            };

            float segThickness = bodyThickness * (0.5f - i * 0.05f);
            GameObject segment = CreateBezierTube(segPoints, segThickness, 10, 8);
            segment.name = $"neck_segment_{i}";
            segment.transform.SetParent(transform);
            segment.transform.localPosition = new Vector3(0.1f, 0, 0);
            ApplyMaterial(segment, primaryColor);

            // more details
            if (i < segmentCount - 1) {
                GameObject joint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                joint.name = "neck_joint";
                joint.transform.SetParent(transform);

                joint.transform.localPosition = segEnd + new Vector3(0.1f, 0, 0);
                joint.transform.localScale = Vector3.one * segThickness * 1.5f;

                ApplyMaterial(joint, secondaryColor);
            }

            for (int j = 0; j < 3; j++) {
                float t = (i + 0.5f) / 3f;
                Vector3 ridgePos = EvaluateCubicBezier(segPoints, t);
                Vector3 tangent = EvaluateCubicBezierDerivative(segPoints, t).normalized;

                // getting orientation
                Vector3 up = Vector3.up;

                if (Mathf.Abs(Vector3.Dot(tangent, up)) > 0.99f) {
                    up = Vector3.right;
                }
                Vector3 right = Vector3.Cross(tangent, up).normalized;
                up = Vector3.Cross(right, tangent).normalized;
                GameObject ridge = CreateCone(segThickness * 0.08f, segThickness * 0.2f, 6);
                ridge.name = "neck_ridge";
                ridge.transform.SetParent(transform);
                ridge.transform.localPosition = ridgePos + up * segThickness * 0.6f;
                ridge.transform.localRotation = Quaternion.LookRotation(up);
                ApplyMaterial(ridge, secondaryColor);
            }
        }
    }

    // making the head
    void CreateHead() {
        GameObject head = new GameObject("head");
        head.transform.SetParent(transform);

        Vector3[] controlPoints = new Vector3[] {
            new Vector3(0, 0.5f, 0),
            new Vector3(0.1f + (-neckLength * 0.3f), 0.6f, 0),
            new Vector3(0.1f + (-neckLength * 0.7f), 0.7f, 0),
            new Vector3(0.1f + (-neckLength), 0.8f, 0)
        };

        Vector3 endPos = EvaluateCubicBezier(controlPoints, 1.0f);
        head.transform.localPosition = endPos - new Vector3(0.05f, 0.0f, 0.0f);

        float size = bodyThickness * 0.8f;

        switch (headType) {
            case 0:
                CreateLongHead(head, size, includeEyes: false);
                break;
            case 1:
                CreateRoundHead(head, size, includeEyes: false);
                break;
            case 2:
                CreateBoxyHead(head, size, includeEyes: false);
                break;
        }

        ApplyMaterialToChildren(head, secondaryColor);

        // coloring the horns
        foreach (Transform child in head.GetComponentsInChildren<Transform>()) {
            if (child.name.Contains("horn")) {
                MeshRenderer mr = child.GetComponent<MeshRenderer>();
                if (mr != null) {
                    Material hornMat = new Material(Shader.Find("Standard"));
                    // rgb 204, 145, 181 = 0.8, 0.57, 0.71
                    hornMat.color = new Color(Random.Range(0.75f, 0.85f), Random.Range(0.55f, 0.65f), Random.Range(0.65f, 0.75f));
                    mr.material = hornMat;
                }
            }
        }

        float offset;
        switch (headType) {
            case 0:
                offset = -size * 0.28f;
                break;
            case 1:
                offset = -size * 0.25f;
                break;
            case 2:
                offset = -size * 0.27f;
                break;
            default:
                offset = -size * 0.25f;
                break;
        }

        // making the eyes
        CreateEyes(head, size, offset);
    }

    // creating a head with a long nose
    void CreateLongHead(GameObject parent, float size, bool includeEyes) {
        float headRadius = size * 0.35f;
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.transform.SetParent(parent.transform);
        head.transform.localPosition = Vector3.zero;
        head.transform.localScale = Vector3.one * size * 0.7f;

        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        nose.transform.SetParent(parent.transform);
        nose.transform.localRotation = Quaternion.Euler(0, 0, 90);
        nose.transform.localScale = new Vector3(size * 0.4f, size * 0.6f, size * 0.4f);
        nose.transform.localPosition = new Vector3(-headRadius - (size * 0.3f), 0, 0);

        // making eyes
        if (includeEyes) {
            CreateEyes(parent, size, -headRadius * 0.6f);
        }

        // making nostrils
        float noseEnd = -headRadius - (size * 0.3f) - (size * 0.6f);

        for (int i = -1; i <= 1; i += 2) {
            GameObject nostril = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            nostril.name = "nostril";
            nostril.transform.SetParent(parent.transform);
            nostril.transform.localPosition = new Vector3(noseEnd, -size * 0.05f, i * size * 0.12f);
            nostril.transform.localScale = new Vector3(size * 0.12f, size * 0.08f, size * 0.08f);
            nostril.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }

        // making horn
        for (int j = -1; j <= 1; j += 2) {
            GameObject horn = CreateCone(0.05f, 0.3f, 8);
            horn.name = "horn";
            horn.transform.SetParent(parent.transform);
            horn.transform.localPosition = new Vector3(headRadius * 0.3f, headRadius * 0.2f, j * headRadius * 0.6f);
            horn.transform.localRotation = Quaternion.Euler(30 * j, -30f * j, 0);
        }
    }

    void CreateRoundHead(GameObject parent, float size, bool includeEyes) {
        // making head
        float headRadius = size * 0.35f;
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.transform.SetParent(parent.transform);
        head.transform.localPosition = Vector3.zero;
        head.transform.localScale = new Vector3(size * 0.8f, size * 0.7f, size * 0.8f);

        // making nose
        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        nose.transform.SetParent(parent.transform);
        nose.transform.localPosition = new Vector3(-headRadius - size * 0.25f, -0.05f, 0);
        nose.transform.localScale = Vector3.one * size * 0.5f;

        // makin eyes
        if (includeEyes) {
            CreateEyes(parent, size, -headRadius * 0.6f);
        }

        // making nostrils
        float noseEnd = -headRadius - size * 0.45f;
        for (int i = -1; i <= 1; i += 2) {
            GameObject nostril = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            nostril.name = "nostril";
            nostril.transform.SetParent(parent.transform);
            nostril.transform.localPosition = new Vector3(noseEnd, -0.05f, i * size * 0.12f);
            nostril.transform.localScale = Vector3.one * size * 0.12f;
        }
    }

    void CreateBoxyHead(GameObject parent, float size, bool includeEyes) {
        // making head
        float headRadius = size * 0.3f;
        float headHeight = size * 0.5f;

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.transform.SetParent(parent.transform);
        head.transform.localPosition = Vector3.zero;
        head.transform.localScale = new Vector3(size * 0.6f, headHeight, size * 0.6f);

        // making nose
        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
        nose.transform.SetParent(parent.transform);
        nose.transform.localPosition = new Vector3(-headRadius - size * 0.25f, 0, 0);
        nose.transform.localRotation = Quaternion.identity;
        nose.transform.localScale = new Vector3(size * 0.5f, size * 0.3f, size * 0.4f);

        // making eyes
        if (includeEyes) {
            CreateEyes(parent, size, -headRadius * 0.6f);
        }

        // making nostrils
        float noseEnd = -headRadius - size * 0.25f - (size * 0.25f);
        for (int i = -1; i <= 1; i += 2) {
            GameObject nostril = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            nostril.name = "nostril";
            nostril.transform.SetParent(parent.transform);
            nostril.transform.localPosition = new Vector3(noseEnd + size * 0.03f, -size * 0.05f, i * size * 0.12f);
            nostril.transform.localScale = new Vector3(size * 0.12f, size * 0.08f, size * 0.08f);
            nostril.transform.localRotation = Quaternion.identity;
        }

        // making horn
        GameObject horn = CreateCone(0.05f, 0.25f, 8);
        horn.name = "horn";
        horn.transform.SetParent(parent.transform);
        //horn.transform.localPosition = new Vector3(-0.1f, headHeight * 0.5f, 0);
        horn.transform.localPosition = new Vector3(-size * 0.1f, headHeight * 0.5f, 0);
        horn.transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    void CreateEyes(GameObject parent, float size, float offset) {
        for (int i = -1; i <= 1; i += 2) {
            // making main eye
            GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eye.transform.SetParent(parent.transform);
            eye.transform.localPosition = new Vector3(offset, 0.1f, i * size * 0.35f);
            eye.transform.localScale = Vector3.one * 0.15f;

            // making pupil
            GameObject pupil = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pupil.transform.SetParent(eye.transform);
            pupil.transform.localPosition = new Vector3(0.5f, 0, 0);
            pupil.transform.localScale = Vector3.one * 0.25f;

            eye.transform.localRotation = Quaternion.Euler(0, 180, 0);

            // coloring the eye
            MeshRenderer eyeRenderer = eye.GetComponent<MeshRenderer>();
            Material eyeMat = new Material(Shader.Find("Standard"));
            eyeMat.color = Color.white;
            eyeRenderer.material = eyeMat;

            MeshRenderer pupilRenderer = pupil.GetComponent<MeshRenderer>();
            Material pupilMat = new Material(Shader.Find("Standard"));
            pupilMat.color = new Color(0.1f, 0.1f, 0.3f);
            pupilRenderer.material = pupilMat;
        }
    }

    // craeting the tail
    void CreateTail() {
        Vector3 startPos = new Vector3(bodyLength * 0.9f, 0.4f, 0);
        Vector3[] controlPoints = new Vector3[] {
            startPos,
            startPos + new Vector3(tailLength * 0.3f, -0.1f, 0),
            startPos + new Vector3(tailLength * 0.7f, -0.25f, 0),
            startPos + new Vector3(tailLength, -0.35f, 0)
        };

        controlPoints[1] += new Vector3(0, Random.Range(-0.1f, 0.1f), Random.Range(-0.2f, 0.2f));
        controlPoints[2] += new Vector3(0, Random.Range(-0.2f, 0.2f), Random.Range(-0.3f, 0.3f));

        GameObject tail = CreateBezierTubeTapered(controlPoints, bodyThickness * 0.6f, bodyThickness * 0.15f, 16, 24);
        tail.name = "tail";
        tail.transform.SetParent(transform);
        tail.transform.localPosition = Vector3.zero;
        ApplyMaterial(tail, primaryColor);

        for (int i = 1; i <= 6; i++) {
            float t = i / (float)(6 + 1);
            Vector3 pos = EvaluateCubicBezier(controlPoints, t);
            Vector3 tangent = EvaluateCubicBezierDerivative(controlPoints, t).normalized;
            Vector3 up = Vector3.up;

            if (Mathf.Abs(Vector3.Dot(tangent, up)) > 0.99f) {
                up = Vector3.right;
            }
            Vector3 right = Vector3.Cross(tangent, up).normalized;
            up = Vector3.Cross(right, tangent).normalized;

            float offset = bodyThickness * 0.1f;
            pos += up * offset;

            // making the ring to go around tail
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.transform.SetParent(transform);
            ring.transform.localPosition = pos;
            ring.transform.localRotation = Quaternion.LookRotation(tangent) * Quaternion.Euler(90f, 0, 0);

            float ringRadius = Mathf.Lerp(bodyThickness * 0.5f, bodyThickness * 0.15f, t);
            float ringThickness = 0.03f;

            ring.transform.localScale = new Vector3(ringRadius * 2.8f, ringThickness, ringRadius * 2.8f);

            ApplyMaterial(ring, secondaryColor);
        }

        Vector3 endPoint = EvaluateCubicBezier(controlPoints, 1f);
        GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cap.transform.SetParent(transform);
        cap.transform.localPosition = endPoint;
        cap.transform.localScale = Vector3.one * (bodyThickness * 0.15f);
        ApplyMaterial(cap, secondaryColor);
    }

    // creating legs
    void CreateLegs() {
        for (int i = 0; i < legPositions.Length; i++) {
            for (int j = -1; j <= 1; j += 2) {
                string side;
                if (j > 0)
                {
                    side = "R";
                }
                else {
                    side = "L";
                }
                GameObject leg = new GameObject($"leg_{i}_{side}");
                leg.transform.SetParent(transform);

                float xPos = bodyLength * legPositions[i];
                leg.transform.localPosition = new Vector3(xPos, 0.4f, j * bodyThickness * 0.6f);
                leg.transform.localRotation = Quaternion.Euler(0, j * 180.0f, 0);

                CreateLegType(leg, j);

                // adding joint to make it lok nicer
                AddLegJoint(new Vector3(xPos, 0.4f, j * bodyThickness * 0.6f));

                ApplyMaterialToChildren(leg, secondaryColor);
            }
        }
    }

    // to swap leg types
    void CreateLegType(GameObject parent, int side) {
        switch (legType) {
            case 0:
                CreateRoundLeg(parent, side);
                break;
            case 1:
                CreateToeyLeg(parent, side);
                break;
            case 2:
                CreateBoxyLeg(parent, side);
                break;
        }
    }

    // creating a leg with round foot
    void CreateRoundLeg(GameObject parent, int side) {
        // upper part of leg
        GameObject upperLeg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        upperLeg.transform.SetParent(parent.transform);
        upperLeg.transform.localPosition = new Vector3(0, -legLength * 0.25f, 0);
        upperLeg.transform.localScale = new Vector3(0.15f, legLength * 0.3f, 0.15f);

        // lower part of leg
        GameObject lowerLeg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        lowerLeg.transform.SetParent(parent.transform);
        lowerLeg.transform.localPosition = new Vector3(0.1f, -legLength * 0.75f, 0);
        lowerLeg.transform.localRotation = Quaternion.Euler(0, 0, 20);
        lowerLeg.transform.localScale = new Vector3(0.12f, legLength * 0.3f, 0.12f);

        // the foto
        GameObject foot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foot.transform.SetParent(parent.transform);
        foot.transform.localPosition = new Vector3(0.2f, -legLength, 0);
        foot.transform.localScale = new Vector3(0.25f, 0.1f, 0.25f);

        // adding toes
        for (int i = -1; i <= 1; i++) {
            GameObject toe = CreateCone(0.025f, 0.1f, 6);

            // for middle toe
            float xOffset = 0.265f;
            toe.transform.SetParent(parent.transform);
            if (i == 0) {
                xOffset += 0.05f;
            }
            //toe.transform.localPosition = new Vector3(0.28f, -legLength, i * 0.08f);
            toe.transform.localPosition = new Vector3(xOffset, -legLength, i * 0.08f);
            toe.transform.localRotation = Quaternion.Euler(0, 0, 270);
        }

    }

    // craeting a leg with lots of toes
    void CreateToeyLeg(GameObject parent, int side) {
        // creating upper leg
        GameObject upperLeg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        upperLeg.transform.SetParent(parent.transform);
        upperLeg.transform.localPosition = new Vector3(0, -legLength * 0.25f, 0);
        upperLeg.transform.localScale = new Vector3(0.08f, legLength * 0.3f, 0.08f);

        // creating knee
        GameObject knee = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        knee.transform.SetParent(parent.transform);
        knee.transform.localPosition = new Vector3(0, -legLength * 0.5f, 0);
        knee.transform.localScale = Vector3.one * 0.1f;

        // creating lower leg
        GameObject lowerLeg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        lowerLeg.transform.SetParent(parent.transform);
        lowerLeg.transform.localPosition = new Vector3(0.05f, -legLength * 0.75f, 0);
        lowerLeg.transform.localRotation = Quaternion.Euler(0, 0, 15);
        lowerLeg.transform.localScale = new Vector3(0.06f, legLength * 0.3f, 0.06f);

        // creating ankle
        GameObject ankle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ankle.transform.SetParent(parent.transform);
        ankle.transform.localPosition = new Vector3(0.1f, -legLength, 0);
        ankle.transform.localScale = Vector3.one * 0.08f;

        // making the toes
        for (int i = -1; i <= 1; i++) {
            GameObject toe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            toe.transform.SetParent(parent.transform);

            float zOffset = i * 0.03f;
            float angleOffset = i * 10f;

            toe.transform.localPosition = new Vector3(0.25f, -legLength, zOffset);
            toe.transform.localRotation = Quaternion.Euler(angleOffset, 0, 75);
            toe.transform.localScale = new Vector3(0.04f, 0.15f, 0.04f);
        }
    }

    // creating a leg with like a cubic foot
    void CreateBoxyLeg(GameObject parent, int side) {
        // making upper leg
        GameObject upperLeg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        upperLeg.transform.SetParent(parent.transform);
        upperLeg.transform.localPosition = new Vector3(0, -legLength * 0.25f, 0);
        upperLeg.transform.localScale = new Vector3(0.18f, legLength * 0.28f, 0.18f);

        // making knee
        GameObject knee = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        knee.transform.SetParent(parent.transform);
        knee.transform.localPosition = new Vector3(0, -legLength * 0.5f, 0);
        knee.transform.localScale = Vector3.one * 0.2f;

        // making lower leg
        GameObject lowerLeg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        lowerLeg.transform.SetParent(parent.transform);
        lowerLeg.transform.localPosition = new Vector3(0, -legLength * 0.75f, 0);
        lowerLeg.transform.localScale = new Vector3(0.15f, legLength * 0.28f, 0.15f);

        // making foot
        GameObject foot = GameObject.CreatePrimitive(PrimitiveType.Cube);
        foot.transform.SetParent(parent.transform);
        foot.transform.localPosition = new Vector3(0.1f, -legLength, 0);
        foot.transform.localScale = new Vector3(0.25f, 0.1f, 0.2f);
    }

    // making the creatures's wings
    void CreateWings() {
        float xPos = bodyLength * 0.3f;
        float yPos = 0.6f;
        for (int i = -1; i <= 1; i += 2) {
            string side;
            if (i > 0)
            {
                side = "R";
            }
            else {
                side = "L";
            }
            GameObject wing = new GameObject($"wing_{i}_{side}");
            wing.transform.SetParent(transform);
            wing.transform.localPosition = new Vector3(xPos, yPos, i * bodyThickness * 0.5f);
            wing.transform.localRotation = Quaternion.identity;

            CreateWingType(wing, i);

            if (wingType == 0)
            {
                ApplyMaterialToChildren(wing, primaryColor);
            }
        }
    }



    // swapping between the diff wing types
    void CreateWingType(GameObject parent, int side) {
        switch (wingType) {
            case 0:
                CreateStickWing(parent, side);
                break;
            case 1:
                CreateFeatheredWing(parent, side);
                break;
            case 2:
                CreateDragonWing(parent, side);
                break;
        }
    }

    // creating a wing that kind of looks like a stick
    void CreateStickWing(GameObject parent, int side) {
        // creating the main portion
        GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        arm.transform.SetParent(parent.transform);
        arm.transform.localRotation = Quaternion.Euler(side * 40, 0, 0);
        arm.transform.localScale = new Vector3(0.05f, wingSize * 0.4f, 0.05f);

        Vector3 armOffset = arm.transform.localRotation * new Vector3(0, wingSize * 0.4f, 0);
        arm.transform.localPosition = armOffset * 0.5f;
        Vector3 armEnd = armOffset;

        // creating the things that span out of the stick
        int wingCount = 4;
        Vector3[] wingerEnds = new Vector3[wingCount + 1];
        for (int i = 0; i < wingCount; i++) {
            GameObject wing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wing.transform.SetParent(parent.transform);

            //float angleSpread = 60f;
            float angle = -60f * 0.5f + (60f / (wingCount - 1)) * i;
            float wingLength = wingSize * (0.6f - i * 0.08f);

            wing.transform.localRotation = Quaternion.Euler(side * angle, 0, 0);
            wing.transform.localScale = new Vector3(0.04f, wingLength * 0.5f, 0.04f);

            Vector3 wingOffset = wing.transform.localRotation * new Vector3(0, wingLength, 0);
            wing.transform.localPosition = armEnd + wingOffset * 0.5f;

            wingerEnds[i + 1] = armEnd + wingOffset;
        }
    }

    // creating a wing with lots of feathers
    void CreateFeatheredWing(GameObject parent, int side) {
        // creating upper part
        GameObject upperArm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        upperArm.transform.SetParent(parent.transform);
        upperArm.transform.localPosition = Vector3.zero;
        upperArm.transform.localRotation = Quaternion.Euler(side * 40, 0, 0);
        upperArm.transform.localScale = new Vector3(0.08f, wingSize * 0.3f, 0.08f);

        Vector3 upperArmEnd = upperArm.transform.localRotation * new Vector3(0, wingSize * 0.3f, 0);
        upperArm.transform.localPosition = upperArmEnd * 0.5f;

        // creating lower part
        GameObject forearm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        forearm.transform.SetParent(parent.transform);
        forearm.transform.localRotation = Quaternion.Euler(side * 25, 0, 0);
        forearm.transform.localScale = new Vector3(0.06f, wingSize * 0.5f, 0.06f);

        Vector3 forearmOffset = forearm.transform.localRotation * new Vector3(0, wingSize * 0.5f, 0);
        forearm.transform.localPosition = upperArmEnd + forearmOffset * 0.5f;
        Vector3 forearmEnd = upperArmEnd + forearmOffset;

        ApplyMaterial(upperArm, featherColor);
        ApplyMaterial(forearm, featherColor);

        for (int i = 0; i < 6; i++) {
            GameObject feather = GameObject.CreatePrimitive(PrimitiveType.Cube);
            feather.transform.SetParent(parent.transform);

            float t = (i + 1) / 6f;
            Vector3 featherBase = upperArmEnd + forearmOffset * t;

            float featherLength = wingSize * (0.6f + t * 0.3f);
            float featherWidth = wingSize * 0.15f;

            float angle = side * (15 + i * 8);
            feather.transform.localRotation = Quaternion.Euler(angle, 0, side * -10);
            feather.transform.localScale = new Vector3(0.03f, featherLength, featherWidth);

            Vector3 featherOffset = feather.transform.localRotation * new Vector3(0, featherLength * 0.5f, 0);
            feather.transform.localPosition = featherBase + featherOffset;

            ApplyMaterial(feather, featherColor);
        }

        for (int j = 0; j < 3; j++) {
            GameObject feather = GameObject.CreatePrimitive(PrimitiveType.Cube);
            feather.transform.SetParent(parent.transform);

            float t = (j + 1) / (float)(4);
            Vector3 featherBase = upperArmEnd * t;

            float featherLength = wingSize * 0.5f;
            float featherWidth = wingSize * 0.18f;

            float angle = side * (5 + j * 6);
            feather.transform.localRotation = Quaternion.Euler(angle, 0, side * -5);
            feather.transform.localScale = new Vector3(0.03f, featherLength, featherWidth);

            Vector3 featherOffset = feather.transform.localRotation * new Vector3(0, featherLength * 0.5f, 0);
            feather.transform.localPosition = featherBase + featherOffset;

            ApplyMaterial(feather, featherColor);
        }

        for (int k = 0; k < 3; k++) {
            GameObject feather = GameObject.CreatePrimitive(PrimitiveType.Cube);
            feather.transform.SetParent(parent.transform);

            float yPos = wingSize * (0.05f + k * 0.08f);
            float featherLength = wingSize * 0.3f;

            feather.transform.localRotation = Quaternion.Euler(side * 10, 0, 0);
            feather.transform.localScale = new Vector3(0.02f, featherLength, wingSize * 0.12f);

            Vector3 featherOffset = feather.transform.localRotation * new Vector3(0, featherLength * 0.5f, 0);
            feather.transform.localPosition = new Vector3(0, yPos, 0) + featherOffset;

            ApplyMaterial(feather, featherColor);
        }
    }

    // creating a dragon wing
    void CreateDragonWing(GameObject parent, int side) {
        // making upper arm of wing
        GameObject upperArm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        upperArm.transform.SetParent(parent.transform);
        upperArm.transform.localPosition = Vector3.zero;
        upperArm.transform.localRotation = Quaternion.Euler(side * 40, 0, 0);
        upperArm.transform.localScale = new Vector3(0.12f, wingSize * 0.3f, 0.12f);

        Vector3 upperArmEnd = upperArm.transform.localRotation * new Vector3(0, wingSize * 0.3f, 0);
        upperArm.transform.localPosition = upperArmEnd * 0.5f;

        ApplyMaterial(upperArm, dragonWingColorOne);

        // creating joint part
        GameObject elbow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        elbow.transform.SetParent(parent.transform);
        elbow.transform.localPosition = upperArmEnd;
        elbow.transform.localScale = Vector3.one * 0.15f;

        ApplyMaterial(elbow, dragonWingColorOne);

        // creating lower part
        GameObject forearm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        forearm.transform.SetParent(parent.transform);
        forearm.transform.localRotation = Quaternion.Euler(side * 50, 0, 0);
        forearm.transform.localScale = new Vector3(0.1f, wingSize * 0.35f, 0.1f);

        Vector3 forearmOffset = forearm.transform.localRotation * new Vector3(0, wingSize * 0.35f, 0);
        forearm.transform.localPosition = upperArmEnd + forearmOffset * 0.5f;
        Vector3 forearmEnd = upperArmEnd + forearmOffset;

        ApplyMaterial(forearm, dragonWingColorOne);

        // creating like a wrist joint
        GameObject wrist = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        wrist.transform.SetParent(parent.transform);
        wrist.transform.localPosition = forearmEnd;
        wrist.transform.localScale = Vector3.one * 0.12f;

        ApplyMaterial(wrist, dragonWingColorOne);

        Vector3[] wings = new Vector3[3];
        for (int i = 0; i < 3; i++) {
            GameObject wing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wing.transform.SetParent(parent.transform);

            float angle = -25 + i * 25;
            float wingLength = wingSize * (0.7f - i * 0.1f);

            wing.transform.localRotation = Quaternion.Euler(side * angle, 0, 0);
            wing.transform.localScale = new Vector3(0.07f, wingLength * 0.5f, 0.07f);

            Vector3 wingOffset = wing.transform.localRotation * new Vector3(0, wingLength, 0);
            wing.transform.localPosition = forearmEnd + wingOffset * 0.5f;
            wings[i] = forearmEnd + wingOffset;

            ApplyMaterial(wing, dragonWingColorOne);

            GameObject spike = CreateCone(0.06f, 0.2f, 8);
            spike.transform.SetParent(parent.transform);
            spike.transform.localPosition = wings[i];
            spike.transform.localRotation = wing.transform.localRotation * Quaternion.Euler(side * 90, 0, 0);

            ApplyMaterial(spike, dragonWingColorOne);

        }

        // adding the membrane thing that goes between the wing bone parts
        GameObject membrane1 = CreateDoubleSidedMembrane(new Vector3[] { Vector3.zero, upperArmEnd, forearmEnd, wings[0] }, parent);
        ApplyDragonMembrane(membrane1, 0.65f);

        GameObject membrane2 = CreateDoubleSidedMembrane(new Vector3[] { forearmEnd, wings[0], wings[1], (forearmEnd + wings[0] + wings[1]) / 3f }, parent);
        ApplyDragonMembrane(membrane2, 0.7f);

        GameObject membrane3 = CreateDoubleSidedMembrane(new Vector3[] { forearmEnd, wings[1], wings[2], (forearmEnd + wings[1] + wings[2]) / 3f }, parent);
        ApplyDragonMembrane(membrane3, 0.7f);
    }

    // adding the membrane things between wing bones
    void ApplyDragonMembrane(GameObject membrane, float loc) {
        MeshRenderer mr = membrane.GetComponent<MeshRenderer>();

        if (mr != null) {
            Material mat = new Material(Shader.Find("Standard"));

            Color membraneColor = dragonWingColorTwo * 0.8f;
            mat.color = new Color(membraneColor.r, membraneColor.g, membraneColor.b, loc);
            mr.material = mat;
        }
    }

    // making the membranes double sided
    GameObject CreateDoubleSidedMembrane(Vector3[] points, GameObject parent) { 
        GameObject membrane = new GameObject("Membrane");
        membrane.transform.SetParent(parent.transform);
        membrane.transform.localPosition = Vector3.zero;

        MeshFilter mf = membrane.AddComponent<MeshFilter>();
        MeshRenderer mr = membrane.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector3> normals = new List<Vector3>();

        vertices.AddRange(points);

        Vector3 v1 = points[1] - points[0];
        Vector3 v2 = points[2] - points[0];
        Vector3 normal = Vector3.Cross(v1, v2).normalized;

        for (int i = 0; i < points.Length; i++) {
            normals.Add(normal);
        }

        if (points.Length == 4) {
            // triangle 1
            triangles.Add(0);
            triangles.Add(1);
            triangles.Add(2);

            // triangle 2
            triangles.Add(0);
            triangles.Add(2);
            triangles.Add(3);

            // triangle 3
            triangles.Add(0);
            triangles.Add(2);
            triangles.Add(1);

            // triangle 3
            triangles.Add(0);
            triangles.Add(3);
            triangles.Add(2);
        }
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.normals = normals.ToArray();
        mesh.RecalculateBounds();

        mf.mesh = mesh;

        return membrane;
    }

    // bezier tube method
    GameObject CreateBezierTube(Vector3[] controlPoints, float radius, int radiusSegments, int lengthSegments) {
        GameObject tube = new GameObject("BezierTube");
        MeshFilter mf = tube.AddComponent<MeshFilter>();
        MeshRenderer mr = tube.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector3> normals = new List<Vector3>();

        for (int i = 0; i <= lengthSegments; i++) {
            float t = i / (float)lengthSegments;
            Vector3 point = EvaluateCubicBezier(controlPoints, t);
            Vector3 tangent = EvaluateCubicBezierDerivative(controlPoints, t).normalized;

            Vector3 up = Vector3.up;
            if (Mathf.Abs(Vector3.Dot(tangent, up)) > 0.99f) {
                up = Vector3.right;
            }

            Vector3 right = Vector3.Cross(tangent, up).normalized;
            up = Vector3.Cross(right, tangent).normalized;

            for (int j = 0; j < radiusSegments; j++) {
                float angle = (j / (float) radiusSegments) * Mathf.PI * 2f;
                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * radius;
                vertices.Add(point + offset);
                normals.Add(offset.normalized);
            }
        }

        for (int k = 0; k < lengthSegments; k++) {
            for (int l = 0; l < radiusSegments; l++) {
                int curr = k * radiusSegments + l;
                int next = k * radiusSegments + (l + 1) % radiusSegments;
                int currNext = (k + 1) * radiusSegments + l;
                int nextNext = (k + 1) * radiusSegments + (l + 1) % radiusSegments;

                triangles.Add(curr);
                triangles.Add(currNext);
                triangles.Add(next);

                triangles.Add(next);
                triangles.Add(currNext);
                triangles.Add(nextNext);
            }
        }

        int startCapIndx = vertices.Count;
        Vector3 startCenter = EvaluateCubicBezier(controlPoints, 0.0f);
        Vector3 startTangent = EvaluateCubicBezierDerivative(controlPoints, 0.0f).normalized;
        vertices.Add(startCenter);
        normals.Add(-startTangent);

        int endCapIndx = vertices.Count;
        Vector3 endCenter = EvaluateCubicBezier(controlPoints, 1.0f);
        Vector3 endTangent = EvaluateCubicBezierDerivative(controlPoints, 1.0f).normalized;
        vertices.Add(endCenter);
        normals.Add(endTangent);

        for (int n = 0; n < radiusSegments; n++) {
            int curr = n;
            int next = (n + 1) % radiusSegments;

            triangles.Add(startCapIndx);
            triangles.Add(curr);
            triangles.Add(next);
        }

        int lastRingStart = lengthSegments * radiusSegments;
        for (int p = 0; p < radiusSegments; p++) {
            int curr = lastRingStart + p;
            int next = lastRingStart + ((p + 1) % radiusSegments);

            triangles.Add(endCapIndx);
            triangles.Add(next);
            triangles.Add(curr);
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.normals = normals.ToArray();
        mesh.RecalculateBounds();

        mf.mesh = mesh;
        return tube;
    }

    // creating a tapered bezier tube
    GameObject CreateBezierTubeTapered(Vector3[] controlPoints, float startRadius, float endRadius, int radiusSegments, int lengthSegments) {
        GameObject tube = new GameObject("BezierTubeTapered");
        MeshFilter mf = tube.AddComponent<MeshFilter>();
        MeshRenderer mr = tube.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector3> normals = new List<Vector3>();

        for (int i = 0; i <= lengthSegments; i++) {
            float t = i / (float) lengthSegments;
            Vector3 point = EvaluateCubicBezier(controlPoints, t);
            Vector3 tangent = EvaluateCubicBezierDerivative(controlPoints, t).normalized;
            float radius = Mathf.Lerp(startRadius, endRadius, t);

            Vector3 up = Vector3.up;
            if (Mathf.Abs(Vector3.Dot(tangent, up)) > 0.99f) {
                up = Vector3.right;
            }

            Vector3 right = Vector3.Cross(tangent, up).normalized;
            up = Vector3.Cross(right, tangent).normalized;

            for (int j = 0; j < radiusSegments; j++) {
                float angle = (j / (float) radiusSegments) * Mathf.PI * 2f;
                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * radius;
                vertices.Add(point + offset);
                normals.Add(offset.normalized);
            }
        }

        for (int m = 0; m < lengthSegments; m++) {
            for (int n = 0; n < radiusSegments; n++) {
                int current = m * radiusSegments + n;
                int next = m * radiusSegments + (n + 1) % radiusSegments;
                int currentNext = (m + 1) * radiusSegments + n;
                int nextNext = (m + 1) * radiusSegments + (n + 1) % radiusSegments;

                triangles.Add(current);
                triangles.Add(currentNext);
                triangles.Add(next);

                triangles.Add(next);
                triangles.Add(currentNext);
                triangles.Add(nextNext);

            }
        }

        int StartCapIndx = vertices.Count;
        Vector3 startCenter = EvaluateCubicBezier(controlPoints, 0.0f);
        Vector3 startTangent = EvaluateCubicBezierDerivative(controlPoints, 0.0f).normalized;
        vertices.Add(startCenter);
        normals.Add(-startTangent);

        int endCenterIndx = vertices.Count;
        Vector3 endCenter = EvaluateCubicBezier(controlPoints, 1.0f);
        Vector3 endTangent = EvaluateCubicBezierDerivative(controlPoints, 1.0f).normalized;
        vertices.Add(endCenter);
        normals.Add(endTangent);

        for (int p = 0; p < radiusSegments; p++) {
            int curr = p;
            int next = (p + 1) % radiusSegments;

            triangles.Add(StartCapIndx);
            triangles.Add(curr);
            triangles.Add(next);
        }

        int lastRingStart = lengthSegments * radiusSegments;
        for (int q = 0; q < radiusSegments; q++) {
            int curr = lastRingStart + q;
            int next = lastRingStart + ((q + 1) % radiusSegments);

            triangles.Add(endCenterIndx);
            triangles.Add(next);
            triangles.Add(curr);
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.normals = normals.ToArray();
        mesh.RecalculateBounds();

        mf.mesh = mesh;

        return tube;
    }

    // bezier tube with catmull rom
    GameObject CreateCatmullBezierTube(Vector3[] controlPoints, float radius, int radiusSegments, int lengthSegments) {
        GameObject tube = new GameObject("MultiSegmentBezierTube");
        MeshFilter mf = tube.AddComponent<MeshFilter>();
        MeshRenderer mr = tube.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector3> normals = new List<Vector3>();

        for (int i = 0; i <= lengthSegments; i++) {
            float t = i / (float) lengthSegments;

            //catmul rom
            float scaledT = t * (controlPoints.Length - 1);
            int segmentIndex = Mathf.Min((int) scaledT, controlPoints.Length - 2);
            float localT = scaledT - segmentIndex;

            Vector3 p0 = controlPoints[Mathf.Max(segmentIndex - 1, 0)];
            Vector3 p1 = controlPoints[segmentIndex];
            Vector3 p2 = controlPoints[segmentIndex + 1];
            Vector3 p3 = controlPoints[Mathf.Min(segmentIndex + 2, controlPoints.Length - 1)];

            // positioning
            Vector3 point = 0.5f * ((2f * p1) + (-p0 + p2) * localT + (2f * p0 - 5f * p1 + 4f * p2 - p3) * (localT * localT) + (-p0 + 3f * p1 - 3f * p2 + p3) * (localT * localT * localT));

            // tangent
            Vector3 tangent = 0.5f * ((-p0 + p2) + 2f * (2f * p0 - 5f * p1 + 4f * p2 - p3) * localT + 3f * (-p0 + 3f * p1 - 3f * p2 + p3) * (localT * localT));
            tangent.Normalize();

            Vector3 up = Vector3.up;
            if (Mathf.Abs(Vector3.Dot(tangent, up)) > 0.99f) {
                up = Vector3.right;
            }

            Vector3 right = Vector3.Cross(tangent, up).normalized;
            up = Vector3.Cross(right, tangent).normalized;

            for (int j = 0; j < radiusSegments; j++)
            {
                float angle = (j / (float) radiusSegments) * Mathf.PI * 2f;
                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * radius;
                vertices.Add(point + offset);
                normals.Add(offset.normalized);
            }
        }

        // triangles
        for (int k = 0; k < lengthSegments; k++)
        {
            for (int l = 0; l < radiusSegments; l++)
            {
                int current = k * radiusSegments + l;
                int next = k * radiusSegments + (l + 1) % radiusSegments;
                int currentNext = (k + 1) * radiusSegments + l;
                int nextNext = (k + 1) * radiusSegments + (l + 1) % radiusSegments;

                triangles.Add(current);
                triangles.Add(currentNext);
                triangles.Add(next);

                triangles.Add(next);
                triangles.Add(currentNext);
                triangles.Add(nextNext);
            }
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.normals = normals.ToArray();
        mesh.RecalculateBounds();

        mf.mesh = mesh;
        return tube;
    }

    // cubic bezier method
    Vector3 EvaluateCubicBezier(Vector3[] points, float t) {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector3 p = uuu * points[0];
        p += 3 * uu * t * points[1];
        p += 3 * u * tt * points[2];
        p += ttt * points[3];

        return p;
    }

    // getting cubic bezier derivative
    Vector3 EvaluateCubicBezierDerivative(Vector3[] points, float t) {
        float u = 1 - t;
        float uu = u * u;
        float tt = t * t;

        Vector3 p = 3 * uu * (points[1] - points[0]);
        p += 6 * u * t * (points[2] - points[1]);
        p += 3 * tt * (points[3] - points[2]);

        return p;
    }

    // applying the materials
    void ApplyMaterial(GameObject obj, Color color) {
        MeshRenderer mr = obj.GetComponent<MeshRenderer>();
        if (mr != null) {
            if (bodyMaterial != null)
            {
                mr.material = new Material(bodyMaterial);
                mr.material.color = color;
            }
            else {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                mr.material = mat;
            }
        }
    }

    // applying chilren materials
    void ApplyMaterialToChildren(GameObject obj, Color color) {
        MeshRenderer[] renderers = obj.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer mr in renderers) {
            if (bodyMaterial == null)
            {
                mr.material = new Material(bodyMaterial);
                mr.material.color = color;
            }
            else
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                mr.material = mat;
            }
        }
    }

    // creating cone shape
    GameObject CreateCone(float radius, float height, int segments) {
        GameObject cone = new GameObject("Cone");
        MeshFilter mf = cone.AddComponent<MeshFilter>();
        MeshRenderer mr = cone.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector3> normals = new List<Vector3>();

        vertices.Add(new Vector3(0, height, 0));
        normals.Add(Vector3.up);

        vertices.Add(new Vector3(0, 0, 0));
        normals.Add(Vector3.down);

        for (int i = 0; i <= segments; i++) {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            vertices.Add(new Vector3(x, 0, z));
            Vector3 normal = new Vector3(x, radius, z).normalized;
            normals.Add(normal);

            vertices.Add(new Vector3(x, 0, z));
            normals.Add(Vector3.down);
        }

        for (int j = 0; j < segments; j++) {
            int curr = 2 + j * 2;
            int next = 2 + ((j + 1) % segments) * 2;

            triangles.Add(0);
            triangles.Add(next);
            triangles.Add(curr);
        }

        for (int k = 0; k < segments; k++){
            int curr = 3 + k * 2;
            int next = 3 + ((k + 1) % segments) * 2;

            triangles.Add(1);
            triangles.Add(curr);
            triangles.Add(next);
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.normals = normals.ToArray();
        mesh.RecalculateBounds();

        mf.mesh = mesh;

        return cone;
    }
}