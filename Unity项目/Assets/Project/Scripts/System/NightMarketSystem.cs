using System.Collections.Generic;

using System.Linq;

using UnityEngine;



namespace FlavorJourney.RogueLite

{

public class NightMarketSystem

{

private GameState gameState;

private GameBalanceConfig balance;

// 当前营业状态

private List<DishForSale> dishesForSale;

private int totalRevenue;

private int totalCustomers;

public NightMarketSystem(GameState state, GameBalanceConfig config)

{

gameState = state;

balance = config;

}

/// <summary>

/// 开始夜间营业

/// </summary>

public void StartNightMarket()

{

dishesForSale = new List<DishForSale>();

totalRevenue = 0;

totalCustomers = 0;

Debug.Log($"[夜市] 第{gameState.currentDay}天营业开始");

}

/// <summary>

/// 制作菜肴并上架

/// </summary>

public DishForSale CookAndAddDish(RecipeData recipe, int price)

{

// 检查食材

if (!HasIngredientsFor(recipe))

{

Debug.LogWarning($"[夜市] 食材不足，无法制作{recipe.displayName}");

return null;

}

// 消耗食材

ConsumeIngredients(recipe);

// 计算品质（受士气影响）

int quality = CalculateDishQuality(recipe);

var dish = new DishForSale

{

recipe = recipe,

quality = quality,

price = price,

soldCount = 0

};

dishesForSale.Add(dish);

Debug.Log($"[夜市] 制作了 {recipe.displayName} (品质:{quality}, 售价:{price})");

return dish;

}

/// <summary>

/// 计算菜肴品质（核心算法）

/// </summary>

private int CalculateDishQuality(RecipeData recipe)

{

int baseScore = recipe.baseScore;

// 士气影响系数：士气越低，品质越低

// 公式：品质修正 = 最低保障 + (士气/100) × (1 - 最低保障)

float moraleModifier = balance.minimumQualityModifier +

(gameState.currentMorale / 100f) * (balance.moraleQualityModifier - balance.minimumQualityModifier);

int finalQuality = Mathf.RoundToInt(baseScore * moraleModifier);

// 收藏品加成

float collectibleBonus = GetCollectibleBonus(EffectType.CookingQuality);

finalQuality = Mathf.RoundToInt(finalQuality * (1 + collectibleBonus));

return Mathf.Clamp(finalQuality, 30, 100);

}

/// <summary>

/// 模拟一晚的销售（自动结算）

/// </summary>

public NightMarketResult SimulateNightSales()

{

var result = new NightMarketResult();

foreach (var dish in dishesForSale)

{

// 计算这道菜能吸引多少顾客

int customers = CalculateCustomerCount(dish);

dish.soldCount = customers;

int revenue = customers * dish.price;

totalCustomers += customers;

totalRevenue += revenue;

result.dishSales.Add(new DishSaleRecord

{

dishName = dish.recipe.displayName,

soldCount = customers,

revenue = revenue

});

Debug.Log($"[夜市] {dish.recipe.displayName} 卖出{customers}份，收入{revenue}金币");

}

// 应用金钱倍率收藏品

float goldMultiplier = 1f + GetCollectibleBonus(EffectType.GoldMultiplier);

totalRevenue = Mathf.RoundToInt(totalRevenue * goldMultiplier);

gameState.ModifyGold(totalRevenue);

result.totalRevenue = totalRevenue;

result.totalCustomers = totalCustomers;

Debug.Log($"[夜市] 今晚营业结束：总收入{totalRevenue}金币，共服务{totalCustomers}位顾客");

// 结算经验值

int exp = Mathf.RoundToInt(totalRevenue * balance.goldToExpRate);

gameState.totalExperience += exp;

result.experienceGained = exp;

return result;

}

/// <summary>

/// 计算顾客数量（核心算法）

/// </summary>

private int CalculateCustomerCount(DishForSale dish)

{

// 品质因子：品质越高，吸引力越强

float qualityFactor = dish.quality / 100f;

qualityFactor = Mathf.Pow(qualityFactor, balance.qualityWeight);

// 价格因子：价格越高，顾客越少

float priceFactor = 1f - Mathf.Clamp01((dish.price - dish.recipe.sellPriceMin) /

(float)(balance.priceThreshold - dish.recipe.sellPriceMin));

priceFactor = Mathf.Pow(priceFactor, balance.priceWeight);

// 基础顾客数 × 品质 × 价格

int customers = Mathf.RoundToInt(balance.baseCustomerCount * qualityFactor * priceFactor);

return Mathf.Max(1, customers); // 至少卖出1份

}

private bool HasIngredientsFor(RecipeData recipe)

{

foreach (var ingredient in recipe.requiredIngredients)

{

if (ingredient == null) continue;

if (!gameState.HasIngredient(ingredient, 1))

{

return false;

}

}

return true;

}

private void ConsumeIngredients(RecipeData recipe)

{

foreach (var ingredient in recipe.requiredIngredients)

{

if (ingredient != null)

{

gameState.RemoveIngredient(ingredient.id);

}

}

}

private float GetCollectibleBonus(EffectType type)

{

float bonus = 0f;

var collectibles = GameDatabase.Instance?.GetCollectibles(gameState.activeCollectibles);

if (collectibles != null)

{

foreach (var c in collectibles.Where(x => x != null && x.effectType == type))

{

bonus += c.effectValue;

}

}

return bonus;

}

}

public class DishForSale

{

public RecipeData recipe;

public int quality; // 30-100

public int price;

public int soldCount;

}

public class NightMarketResult

{

public int totalRevenue;

public int totalCustomers;

public int experienceGained;

public List<DishSaleRecord> dishSales = new List<DishSaleRecord>();

}

public class DishSaleRecord

{

public string dishName;

public int soldCount;

public int revenue;

}

}