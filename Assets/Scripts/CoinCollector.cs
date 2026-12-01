
using UnityEngine;
using TMPro;

public class CoinCollector : MonoBehaviour
{
    private TextMeshProUGUI coinText;

    [Header("Coin Pickup Sound")]
    public AudioClip coinClip;

    [Range(0f, 1f)]
    [SerializeField] private float coinVolume = 1f;

    [SerializeField] private AudioSource pickupSource;

    [Header("Coin Collection Effect")]
    public GameObject coinCollectEffectPrefab;
    public float effectDestroyTime = 2f;

    private int levelCoins = 0;

    void Awake()
    {
        SetupPickupSource();
    }

    private void SetupPickupSource()
    {
        if (pickupSource == null)
            pickupSource = gameObject.AddComponent<AudioSource>();

        pickupSource.playOnAwake = false;
        pickupSource.loop = false;
        pickupSource.spatialBlend = 0f;
    }

    void Start()
    {
        levelCoins = 0;

        GameObject textObj = GameObject.FindGameObjectWithTag("CoinText");

        if (textObj != null)
        {
            coinText = textObj.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            Debug.LogError("CoinText not found! Make sure tag is set.");
        }

        UpdateCoinUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            // Prevent double collection
            if (other.GetComponent<CollectedFlag>() != null)
                return;

            other.gameObject.AddComponent<CollectedFlag>();

            // Spawn coin collection effect
            PlayCoinCollectEffect(other.transform.position);

            // Play existing coin particles
            ParticleSystem[] particles =
                other.GetComponentsInChildren<ParticleSystem>();

            foreach (ParticleSystem ps in particles)
            {
                ps.transform.parent = null;
                ps.Play();
                Destroy(ps.gameObject, ps.main.duration);
            }

            // Play coin sound
            PlayCoinSound();

            // Add level coins
            levelCoins++;

            UpdateCoinUI();

            // Destroy coin
            Destroy(other.gameObject);
        }
    }

    private void PlayCoinCollectEffect(Vector3 position)
    {
        if (coinCollectEffectPrefab == null)
            return;

        GameObject effect = Instantiate(
            coinCollectEffectPrefab,
            position,
            Quaternion.identity
        );

        Destroy(effect, effectDestroyTime);
    }

    private void PlayCoinSound()
    {
        if (pickupSource == null || coinClip == null)
            return;

        AudioManagerPause.Initialize();

        if (AudioManagerPause.IsMuted)
            return;

        pickupSource.pitch = Random.Range(0.95f, 1.05f);
        pickupSource.PlayOneShot(coinClip, coinVolume);
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = levelCoins.ToString();
        }
    }

    public int GetLevelCoins()
    {
        return levelCoins;
    }
}

// Prevent double trigger
public class CollectedFlag : MonoBehaviour { }
