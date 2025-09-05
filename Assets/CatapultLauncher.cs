using UnityEngine;

public class CatapultLauncher : MonoBehaviour
{
    public GameObject rockPrefab;
    public Transform launchPoint;

    private GameObject currentRock;
    private Rigidbody2D rb;
    private Vector2 dragStartPos;
    private bool isDragging = false;
    public float shootRadius = 1.5f;

    public float launchpower = 10f;

    [System.Obsolete]
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float distanceToLaunch = Vector2.Distance(mouseWorldPos, launchPoint.position);

            if(distanceToLaunch <= shootRadius)
            {
                dragStartPos = mouseWorldPos;
                SpawnRock();
                isDragging = true;
            }
            else
            {
                //Ignore click because it's too frar from the catapult
                Debug.Log("Click too far from catapult! Move closer to shoot.");
            }
        }
        else if (Input.GetMouseButtonUp(0) && isDragging)
        {
            Vector2 dragEndPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = dragStartPos - dragEndPos;
            rb.isKinematic = false;
            rb.AddForce(direction * launchpower, ForceMode2D.Impulse);
            isDragging = false;

        }
        else if (isDragging && currentRock != null)
        {
            Vector2 currentPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            currentRock.transform.position = currentPos;
        }
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Mouse Clicked");
        }

    }

    [System.Obsolete]
    void SpawnRock()
    {
        currentRock = Instantiate(rockPrefab, launchPoint.position, Quaternion.identity);
        rb = currentRock.GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
    }
}
