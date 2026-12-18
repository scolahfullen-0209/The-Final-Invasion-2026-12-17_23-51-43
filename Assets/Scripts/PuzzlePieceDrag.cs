
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PuzzlePieceDrag : MonoBehaviour
{
    private Rigidbody2D pieceBody;
    private Camera mainCamera;
    private GridManager gridManager;

    private bool isDragging;

    private Vector3 offset;
    private Vector3 originalPosition;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip pickupSound;
    public AudioClip placementSound;
    public AudioClip invalidPlacementSound;

    void Start()
    {
        pieceBody = GetComponent<Rigidbody2D>();

        mainCamera = Camera.main;
        gridManager = FindObjectOfType<GridManager>();

        originalPosition = transform.position;

        pieceBody.bodyType = RigidbodyType2D.Kinematic;
        pieceBody.gravityScale = 0;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (mainCamera == null || gridManager == null)
            return;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = 0;

        Vector2 mouseWorld =
            new Vector2(mousePosition.x, mousePosition.y);

        if (Input.GetMouseButtonDown(0))
        {
            Collider2D hit =
                Physics2D.OverlapPoint(mouseWorld);

            if (hit != null &&
                hit.attachedRigidbody == pieceBody)
            {
                isDragging = true;

                gridManager.RemovePiece(transform);

                offset = transform.position - mousePosition;

                if (audioSource != null && pickupSound != null)
                    audioSource.PlayOneShot(pickupSound);

                Debug.Log("Picked up: " + gameObject.name);
            }
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            Vector3 newPosition = mousePosition + offset;
            newPosition.z = transform.position.z;

            transform.position = newPosition;
        }

        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;

            Vector3 snappedPosition;

            bool placed = gridManager.TryPlacePiece(
                transform, out snappedPosition);

            Debug.Log(gameObject.name + " placement: " + placed);

            if (placed)
            {
                transform.position = snappedPosition;

                if (audioSource != null && placementSound != null)
                    audioSource.PlayOneShot(placementSound);

                originalPosition = snappedPosition;

                Debug.Log(gameObject.name + " successfully placed!");
            }
            else
            {
                transform.position = originalPosition;

                if (audioSource != null && invalidPlacementSound != null)
                    audioSource.PlayOneShot(invalidPlacementSound);

                Debug.Log(gameObject.name + " returned to original position.");
            }
        }
    }
}
