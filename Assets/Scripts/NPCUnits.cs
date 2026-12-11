/*
* Author: Zhi hng
* Date: 9 December 2026
* Description: Script for the NPC units to move, interact, and run the game mechanics.
*/

using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class NPCUnits : MonoBehaviour
{
    public bool isBoss = false, isBase = false;
    public bool isAlly;
    public Card card;

    public void Initialize(Card cardData, bool ally)
    {
        card = cardData;
        isAlly = ally;
        if (isAlly)
        {
            GameManager.instance.currentSpawnedUnits++;
            GameManager.instance.totalSpawnedUnits++;
            UIManager.instance.UpdateGameUI(false, true);
        }
        UIManager.instance.PlayAudioClip(3);
        BuildVisualModel();
    }
    
    public void InitializeBase(bool isAllyBase)
    {
        if (isAllyBase)
        {
            isBase = true;
            GameManager.instance.currentSpawnedUnits--;
            GameManager.instance.totalSpawnedUnits--;
            UIManager.instance.UpdateGameUI(false, true);
        }
        else
        {
            isBoss = true;
        }
        card.health = 200;
        card.moveSpeed = 0;
        card.range = 0;
        card.damage = 0;
        GameObject arena = ImageTracker.ArenaInstance;
        if (isAlly)
        {
            transform.position += -arena.transform.forward * 0.07f;
        }
        else
        {
            transform.position += arena.transform.forward * 0.07f;
        }
        
        Transform model = visualRoot.GetChild(0);
        model.localScale *= 3f;
        transform.rotation = arena.transform.rotation;
        GetComponent<BoxCollider>().size = new Vector3(0.35f, 0.01f, 0.01f);
        healthBar.color = Color.orange;
        //healthBar.transform.parent.transform.localPosition = Vector3.up * 0.03f;
        RectTransform healthfill = healthBar.rectTransform;
        RectTransform healthback = healthBar.transform.parent.GetChild(0).GetComponent<Image>().rectTransform;
        healthback.sizeDelta = new Vector2(200, healthback.sizeDelta.y);
        healthfill.sizeDelta = new Vector2(195, healthfill.sizeDelta.y);  
    }

    GameObject targetEnemy;
    [SerializeField] GameObject deathEffect;
    [SerializeField] GameObject mergeEffect;
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Image healthBar;
    [SerializeField] Transform projectileSpawnPoint;
    [SerializeField] Transform visualRoot;
    [HideInInspector] public Vector3 moveDirection;
    Collider unitCollider;
    bool isLoaded = true;
    float aggroRange = 0.03f;
    float mergeRange = 0.05f;
    float mergeSpeed = 0.05f;
    [HideInInspector] public bool isMerging = false;
    [HideInInspector] public float maxHealth;
    Animator animator;
    bool isMoving = false;

    void BuildVisualModel()
    {
        foreach (Transform child in visualRoot) //Clear Model when building/rebuilding
        {
            Destroy(child.gameObject);
        }

        int layer = 0;

        GameObject spawnedModel;
        if (card.mergedWith.Count != 0)
        {
            if (card.mergedWith.Contains("B1"))
            {
                spawnedModel = Instantiate(CardManager.instance.GetPrefab("B1", true, true), visualRoot);
                layer++; //Rice always bottom
            }
            if (card.mergedWith.Contains("B2"))
            {
                spawnedModel = Instantiate(CardManager.instance.GetPrefab("B2", true, true), visualRoot); // have a separate model for a tied up seaweed
                //Seaweed dont really have volume
                spawnedModel.transform.localPosition = Vector3.up * 0.004f;
            }
        }

        if (card.mergedWith.Count != 0)
        {
            spawnedModel = Instantiate(CardManager.instance.GetPrefab(card.id, true, true), visualRoot);
        }
        else
        {
            spawnedModel = Instantiate(CardManager.instance.GetPrefab(card.id, true), visualRoot);
        }
            
        spawnedModel.transform.localPosition = Vector3.up * layer * 0.006f;
        layer++;
        if (card.mergedWith.Any(id => id.StartsWith("S")))
        {
            foreach(string id in card.mergedWith)
            {
                if(id.StartsWith("S"))
                {
                    spawnedModel = Instantiate(CardManager.instance.GetPrefab(id, true, true), visualRoot);
                    spawnedModel.transform.localPosition = Vector3.up * layer * 0.006f;
                }
            }
        }
        healthBar.transform.parent.transform.localPosition = Vector3.up * (0.01f + layer * 0.01f);
        healthBar.fillAmount = card.health / maxHealth;
    }
    
    void Start()
    {
        animator = visualRoot.GetComponent<Animator>();
        maxHealth = card.health;
        healthBar.fillAmount = 1f;
        unitCollider = GetComponent<Collider>();
        if (isAlly)
        {
            gameObject.tag = "Ally";
            if (!isBase)
            {
                healthBar.color = Color.green;
                moveDirection = ImageTracker.ArenaInstance.transform.forward;
            }
        }
        else if (!isAlly)
        {
            gameObject.tag = "Enemy";
            if (!isBoss)
            {
                healthBar.color = Color.red;
                moveDirection = -ImageTracker.ArenaInstance.transform.forward;
            }
        }
        StartCoroutine(AIUpdate());
    }
    void Update()
    {
        if (isMerging || isBoss || isBase)
        {
            return;
        }
        if (targetEnemy != null)
        {
            if (Vector3.Distance(transform.position, targetEnemy.transform.position) <= card.range / 100f || unitCollider.bounds.Intersects(targetEnemy.GetComponent<Collider>().bounds)) // convert range from cm to m
            {
                if (isMoving)
                {
                    animator.SetBool("walk", false);
                    isMoving = false;
                }
                if (isLoaded)
                    AttackEnemy();
            }
            else
            {
                if (!isMoving)
                {
                    animator.SetBool("walk", true);
                    isMoving = true;
                }
                MoveTowardEnemy();
            }
        }
        else
        {
            if (!isMoving)
            {
                animator.SetBool("walk", true);
                isMoving = true;
            }
            transform.position += moveDirection * card.moveSpeed / 100 * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }
    }

    IEnumerator AIUpdate()
    {
        while(true)
        {
            if (!isMerging && !isBoss && !isBase)
            {
                if (!card.id.StartsWith("B"))
                {
                    FindMergeableAlly();
                }

                if (targetEnemy == null)
                {
                    FindClosestEnemy();
                }
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (targetEnemy == null && !(isBase || isBoss))
        {
            FindClosestEnemy();
        }
        if ((other.gameObject.CompareTag("AllyProjectile") && !isAlly) || other.gameObject.CompareTag("EnemyProjectile") && isAlly)
        {
            TakeDamage(other.gameObject.GetComponent<DamageSource>().damage);
        }
    }

    void FindClosestEnemy()
    {
        if (isBoss || isBase)
        {
            return;
        }
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, aggroRange + card.range / 100f);

        float closestDistance = Mathf.Infinity;
        GameObject closestEnemy = null;

        foreach (Collider obj in nearbyObjects)
        {
            if (isAlly)
            {
                if (!obj.CompareTag("Enemy"))
                    continue;
            }
            else
            {
                if (!obj.CompareTag("Ally"))
                    continue;
            }

            float distance = Vector3.Distance(transform.position, obj.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = obj.gameObject;
            }
        }

        targetEnemy = closestEnemy;
    }
    void FindMergeableAlly()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, mergeRange);

        foreach (Collider obj in nearbyObjects)
        {
            NPCUnits ally = obj.GetComponent<NPCUnits>();

            if (ally == null)
                continue;

            if (ally == this)
                continue;

            if (ally.card.id == card.id)
            {
                continue;
            }

            if (ally.isMerging)
                continue;

            if (ally.isAlly != isAlly)
                continue;

            if (ally.isBase || ally.isBoss)
            {
                continue;
            }

            if (CardManager.instance.CheckIfCardsCanMerge(card, ally.card))
            {
                if (card.id.StartsWith("S")) //allows specials to merge with basic ingredients
                {
                    ally.maxHealth += maxHealth;
                    ally.card = CardManager.instance.GetMergedCardDetails(ally.card, card);
                    isMerging = true;
                    ally.isMerging = true;
                    print(card.name + " is merging into " + ally.card.name);
                    CardManager.instance.ActivateEffect(ally.card, isAlly);
                    StartCoroutine(MergeMovement(this, ally.transform.position, ally));
                    return;
                }

                //Ingredients control the merging
                maxHealth += ally.maxHealth;
                card = CardManager.instance.GetMergedCardDetails(card, ally.card);
                isMerging = true;
                ally.isMerging = true;
                print(ally.card.name + " is merging into " + card.name);
                CardManager.instance.ActivateEffect(card, isAlly);
                ally.StartCoroutine(MergeMovement(ally, transform.position, this));
                return;
            }
        }
    }

    void MoveTowardEnemy()
    {
        Vector3 direction = (targetEnemy.transform.position - transform.position).normalized;
        gameObject.transform.LookAt(targetEnemy.transform.position);

        transform.position += direction * card.moveSpeed / 100 * Time.deltaTime;
    }

    void AttackEnemy()
    {
        Vector3 direction = (targetEnemy.transform.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);

        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, transform.rotation);
        ProjectileScript projectileScript = projectile.GetComponent<ProjectileScript>();
        projectileScript.Initialize(card.projectileColor, card.areaDamage, isAlly, card.damage);

        animator.SetTrigger("attack");
        isLoaded = false;
        StartCoroutine(AttackCooldown());
    }

    public void TakeDamage(int damage)
    {
        card.health -= damage;
        healthBar.fillAmount = card.health / maxHealth;
        if (card.health <= 0)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
            if (isBoss)
            {
                GameManager.instance.GameEnd(true);
            }
            if (isBase)
            {
                GameManager.instance.GameEnd(false);
            }
            UIManager.instance.PlayAudioClip(4);
            Destroy(gameObject);
        }
    }

    IEnumerator AttackCooldown()
    {
        yield return new WaitForSeconds(card.attackCooldown);
        isLoaded = true;
    }

    IEnumerator MergeMovement(NPCUnits unitToDestroy, Vector3 targetLocation, NPCUnits survivingUnit)
    {
        unitToDestroy.transform.LookAt(targetLocation);

        while(Vector3.Distance(unitToDestroy.transform.position, targetLocation) > 0.001f)
        {
            unitToDestroy.transform.position = Vector3.MoveTowards(unitToDestroy.transform.position, targetLocation, mergeSpeed * Time.deltaTime);
            mergeSpeed += 0.005f;
            yield return null;
        }

        survivingUnit.isMerging = false;
        survivingUnit.BuildVisualModel();
        Instantiate(mergeEffect, targetLocation, Quaternion.identity);

        if (isAlly)
        {
            GameManager.instance.merges++;
            UIManager.instance.PlayAudioClip(6);
        }
        else
        {
            UIManager.instance.PlayAudioClip(7);
        }
            
            
        Destroy(unitToDestroy.gameObject);
    }

    void OnDestroy()
    {
        if (isAlly && !isBase)
        {
            GameManager.instance.currentSpawnedUnits--;
            UIManager.instance.UpdateGameUI(false, true);
        }
    }
}
