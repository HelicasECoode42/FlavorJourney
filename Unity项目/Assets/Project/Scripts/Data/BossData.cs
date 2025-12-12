using UnityEngine;

using System.Collections.Generic;



namespace FlavorJourney.RogueLite

{

[CreateAssetMenu(fileName = "New Boss", menuName = "Game/Boss Data")]

public class BossData : ScriptableObject

{

[Header("基础信息")]

public string bossId;

public string displayName;

public Sprite portrait;

[TextArea(2, 4)]

public string description;

[Header("Boss属性")]

[Tooltip("Boss的基础烹饪水平（60-100）")]

public int baseSkillLevel = 70;

[Tooltip("Boss对特定食材类型的偏好")]

public List<string> preferredIngredientCategories;

[Tooltip("Boss的签名菜（在某回合会使用）")]

public RecipeData signatureRecipe;

[Header("对话")]

public string openingDialogue;

public string winDialogue;

public string loseDialogue;

[Header("奖励")]

public int expReward = 500;

public List<string> unlockRecipeIds; // 击败后解锁的配方

public List<string> unlockCollectibleIds;

}

}