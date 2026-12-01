using System.Collections.Generic;
using UnityEngine;

public class verlet : MonoBehaviour
{
    [Header("Rope")]
    public int segments = 10;
    public float segmentDistances = 1;

    [Header("Constraints")]
    public int constraintSteps = 20;

    [Header("World")]
    public Vector3 gravityForce = Vector3.down*9.81f;
    public float airFriction = 0.9995f;

    private LineRenderer lineRenderer;
    private List<Point> points = new List<Point>();
    private bool gizmosOn;

    public struct Point
    {
        public Vector3 oldPosition;
        public Vector3 newPosition;
        public bool pinned;

        public Point(Vector3 position, bool pinned = false)
        {
            oldPosition = position;
            newPosition = position;
            this.pinned = pinned;
        }
    }

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        GenerateRope(segments, segmentDistances);
    }

    private void Update()
    {
        lineRenderer.enabled = gizmosOn;
        gizmosOn = true;
    }

    private void FixedUpdate()
    {
        UpdateRope();
        
        for(int i = 0; i < constraintSteps; i++)
        {
            UpdateConstraints();
        }

        if(lineRenderer)
            UpdateLineRenderer();
    }

    private void GenerateRope(int _segments, float _segmentDistances)
    {
        lineRenderer.positionCount = _segments;
        for(int i = 0; i < _segments; i++)
        {
            points.Add(new Point(new Vector3(1*(i*_segmentDistances), 0, 0), i == 0));
        }
    }

    private void UpdateLineRenderer()
    {
        for(int i = 0; i < points.Count; i++)
        {
            lineRenderer.SetPosition(i, points[i].newPosition);
        }
    }

    private void UpdateRope()
    {
        Point point0 = points[0];
        point0.newPosition = transform.position;
        points[0] = point0;

        for(int i = 0; i < points.Count; i++)
        {
            Point currentPoint = points[i];
            if(currentPoint.pinned)
                continue;
            
            Vector3 _velocity = currentPoint.newPosition-currentPoint.oldPosition;
            currentPoint.oldPosition = currentPoint.newPosition;
            
            currentPoint.newPosition += (_velocity+(gravityForce/1000))*airFriction;
            
            points[i] = currentPoint;
        }
    }

    private void UpdateConstraints()
    {
        for(int i = 0; i < points.Count-1; i++)
        {
            Point currentPoint = points[i];
            Point nextPoint = points[i+1];

            float distance = Vector3.Magnitude(currentPoint.newPosition-nextPoint.newPosition)-segmentDistances;
            Vector3 direction = Vector3.Normalize(currentPoint.newPosition-nextPoint.newPosition);

            if(i != 0)
                currentPoint.newPosition -= direction*(distance/2);
            
            nextPoint.newPosition += direction*(distance/2);

            points[i] = currentPoint;
            points[i+1] = nextPoint;
        }
    }

    private void OnDrawGizmos()
    {
        gizmosOn = false;
        for(int i = 0; i < points.Count; i++)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(points[i].newPosition, segmentDistances/2);

            if(i == points.Count-1)
                continue;

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(points[i].newPosition, points[i+1].newPosition);
        }
    }
}

// Created By samllea1
