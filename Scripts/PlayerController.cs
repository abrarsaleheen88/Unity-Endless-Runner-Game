using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private Rigidbody playerRb;
    public float gravityModifier;
    public float jumpSpeed = 10f;
    public bool isOnGround = true;
    public bool gameOver = false;
    private Animator playerAnim;
    public ParticleSystem particle;
    public ParticleSystem dirts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
         Physics.gravity *= gravityModifier; 
        playerAnim = GetComponent<Animator>(); 
    }

    // Update is called once per frame
    void Update()
    {
      if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
        {
            playerRb.AddForce(Vector3.up * jumpSpeed , ForceMode.Impulse);
            isOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
            dirts.Pause();
        }

      
    }

    private void OnCollisionEnter(Collision other)
    {
      

        if (other.gameObject.CompareTag("Ground"))
            {
            isOnGround = true;
            gameOver = false;
            particle.Play();
            dirts.Play();
        }

        else if (other.gameObject.CompareTag("Obstacle"))
        {
            {
                gameOver = true;
                Debug.Log("GameOver");
                playerAnim.SetBool("Death_b",true);
                playerAnim.SetInteger("DeathType_int", 1);
                dirts.Pause();
            }
        }
    }
}
