using System.Collections.Generic;
using UnityEngine;

public class verlet : MonoBehaviour
{
    public bool enableCollisions = false;

    [Header("Segments")]
    public int segments = 10;
    public float segmentDistances = 1;
    public float pointRadius = 0.5f;
    public float bounce = 0.95f;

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

            if(i%2 == 0 && enableCollisions)
                SolveCollisions();
        }

        if(lineRenderer)
            UpdateLineRenderer();
    }

    private void GenerateRope(int _segments, float _segmentDistances)
    {
        lineRenderer.positionCount = _segments;
        for(int i = 0; i < _segments; i++)
        {
            points.Add(new Point(new Vector3(1*(i*_segmentDistances), 0, 0)+transform.position, i == 0));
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

    // Collision Solver is WIP
    // i kinda rushed it, but it works.
    private void SolveCollisions()
    {
        for(int i = 0; i < points.Count; i++)
        {
            Point currentPoint = points[i];
            if(currentPoint.pinned)
                continue;

            Vector3 velocity = currentPoint.newPosition-currentPoint.oldPosition;
            
            foreach(Collider collider in Physics.OverlapSphere(currentPoint.newPosition, pointRadius))
            {
                Vector3 closestPoint = collider.ClosestPoint(currentPoint.newPosition);
                Vector3 collisionNormal = (closestPoint-currentPoint.newPosition).normalized;
                float distance = Vector3.Distance(closestPoint, currentPoint.newPosition);

                if(collisionNormal == Vector3.zero)
                {
                    collisionNormal = (collider.transform.position-currentPoint.newPosition).normalized;
                }

                currentPoint.newPosition += collisionNormal*(distance-pointRadius);
                velocity = Vector3.Reflect(velocity, collisionNormal) * bounce;
            }
            
            currentPoint.oldPosition = currentPoint.newPosition-velocity;
            points[i] = currentPoint;
        }
    }

    private void OnDrawGizmos()
    {
        gizmosOn = false;
        for(int i = 0; i < points.Count; i++)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(points[i].newPosition, pointRadius);

            if(i == points.Count-1)
                continue;

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(points[i].newPosition, points[i+1].newPosition);

            Gizmos.color = Color.green;
            foreach(Collider collider in Physics.OverlapSphere(points[i].newPosition, pointRadius))
            {
                Vector3 closestPoint = collider.ClosestPoint(points[i].newPosition)-points[i].newPosition;
                Gizmos.DrawWireSphere(points[i].newPosition+(Vector3.Normalize(closestPoint)*(Vector3.Magnitude(closestPoint)-pointRadius)), pointRadius);
            }
        }
    }
}
