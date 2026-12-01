using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 5.0f;
    [SerializeField] private float _runDistance = 5.0f;
    [SerializeField] private Animator _animator;
    [SerializeField] private NavMeshAgent _navAgent;
    [SerializeField] private GameObject _explosionVFX;
    [SerializeField] private AudioClip _explosionSound;

    private Transform _playerTransform;
    private bool _wasCaptured;
    private bool _hasExploded;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        _playerTransform = GameObject.FindWithTag("Player").transform;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {

        if (Vector3.Distance(transform.position, _playerTransform.position) <= _interactDistance)
        {
            // Use the GetPositionAwayFromPlayer() method to set this object's
            //      NavMeshAgent destination.
            // If used properly, this will make the NPC run away from the player.
                Vector3 destination = GetPositionAwayFromPlayer();
                _navAgent.SetDestination(GetPositionAwayFromPlayer());
                Debug.Log($"Gecko pos: {transform.position}  destination: {destination}", this);
            
        }

        _animator.SetBool("running", _navAgent.velocity.magnitude > 0.0f);

    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private Vector3 GetPositionAwayFromPlayer()
    {
        Vector3 awayFromPlayer = transform.position +
            (transform.position - _playerTransform.position).normalized * _runDistance;
    
        NavMeshHit hit;
        if (NavMesh.SamplePosition(awayFromPlayer, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return transform.position;
    }
    
    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void PickUp ()
    {
        _wasCaptured = true;
        _navAgent.enabled = false;
        enabled = false;
        _animator.SetBool("trapped", true);
    }

    // ------------------------------------------------------------------------
    // Add a built-in Unity method to detect COLLISIONS.
    // IF this NPC was previously captured in the Katamari,
    //      then when it collides with something,
    //      it should explode.

    private void OnCollisionEnter(Collision collision) {

        if (collision.gameObject.GetComponentInParent<Katamari>() != null) return;
        if (collision.gameObject.CompareTag("Player")) return;
        Debug.Log($"{name} hit {collision.gameObject.name}, captured={_wasCaptured}, exploded={_hasExploded}");
        if (_wasCaptured && !_hasExploded) {
            _hasExploded = true; 
            Instantiate(_explosionVFX, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(_explosionSound, transform.position);
            Destroy(gameObject);
        }
    }
}

