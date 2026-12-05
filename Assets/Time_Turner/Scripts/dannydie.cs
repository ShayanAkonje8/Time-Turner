using UnityEngine;

public class dannydie : MonoBehaviour
{
    
    public GameObject endPanel;
    private string Enemy = "Enemy";

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == Enemy)
        {
            endPanel.SetActive(true);
        }
    }
}
