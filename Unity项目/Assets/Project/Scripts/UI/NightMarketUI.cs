using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace FlavorJourney.UI
{
public class NightMarketUI : UIPanel
{
    [Header("制作界面")]
    public Transform recipeListContainer;
    public GameObject recipeButtonPrefab;
    public Text selectedRecipeName;
    public Transform ingredientRequirementContainer;
    public GameObject ingredientIconPrefab;
    public Slider priceSlider;
    public Text priceText;
    public Button cookButton;
    
    [Header("菜肴展示")]
    public Transform dishDisplayContainer;
    public GameObject dishCardPrefab;
    
    [Header("营业结算")]
    public Button startSalesButton;
    public GameObject resultPanel;
    public Text revenueText;
    public Text customerText;
    public Text expText;
    
    private RecipeData selectedRecipe;
    private NightMarketSystem nightMarket;
    private List<DishForSale> preparedDishes = new List<DishForSale>();
    
    protected override void OnShow()
    {
        nightMarket = new NightMarketSystem(GameManager.Instance.gameState, GameBalance.Config);
        nightMarket.StartNightMarket();
        LoadRecipeList();
        resultPanel.SetActive(false);
        startSalesButton.onClick.RemoveAllListeners();
        startSalesButton.onClick.AddListener(StartSales);
    }
    
    private void LoadRecipeList()
    {
        foreach (Transform child in recipeListContainer)
        {
            Destroy(child.gameObject);
        }
        var unlockedRecipes = GameDatabase.Instance.GetAllRecipes()
            .Where(r => GameManager.Instance.gameState.unlockedRecipes.Contains(r.id))
            .ToList();
        foreach (var recipe in unlockedRecipes)
        {
            GameObject btnObj = Instantiate(recipeButtonPrefab, recipeListContainer);
            Button btn = btnObj.GetComponent<Button>();
            Text btnText = btnObj.GetComponentInChildren<Text>();
            btnText.text = recipe.displayName;
            btn.onClick.AddListener(() => SelectRecipe(recipe));
            bool hasIngredients = HasIngredients(recipe);
            btn.interactable = hasIngredients;
            if (!hasIngredients)
            {
                btnText.color = Color.gray;
            }
        }
    }
    
    private bool HasIngredients(RecipeData recipe)
    {
        foreach (var ingredient in recipe.requiredIngredients)
        {
            if (ingredient != null && !GameManager.Instance.gameState.HasIngredient(ingredient, 1))
            {
                return false;
            }
        }
        return true;
    }
    
    private void SelectRecipe(RecipeData recipe)
    {
        selectedRecipe = recipe;
        selectedRecipeName.text = recipe.displayName;
        foreach (Transform child in ingredientRequirementContainer)
        {
            Destroy(child.gameObject);
        }
        foreach (var ingredient in recipe.requiredIngredients)
        {
            if (ingredient != null)
            {
                GameObject iconObj = Instantiate(ingredientIconPrefab, ingredientRequirementContainer);
                Image icon = iconObj.GetComponent<Image>();
                icon.sprite = ingredient.icon;
            }
        }
        priceSlider.minValue = recipe.sellPriceMin;
        priceSlider.maxValue = recipe.sellPriceMax;
        priceSlider.value = (recipe.sellPriceMin + recipe.sellPriceMax) / 2;
        priceSlider.onValueChanged.RemoveAllListeners();
        priceSlider.onValueChanged.AddListener(UpdatePriceText);
        UpdatePriceText(priceSlider.value);
        cookButton.interactable = true;
        cookButton.onClick.RemoveAllListeners();
        cookButton.onClick.AddListener(CookDish);
    }
    
    private void UpdatePriceText(float value)
    {
        priceText.text = $"售价: {Mathf.RoundToInt(value)}金币";
    }
    
    private void CookDish()
    {
        if (selectedRecipe == null) return;
        int price = Mathf.RoundToInt(priceSlider.value);
        var dish = nightMarket.CookAndAddDish(selectedRecipe, price);
        if (dish != null)
        {
            preparedDishes.Add(dish);
            DisplayDish(dish);
            LoadRecipeList();
            AudioManager.Instance?.PlaySFX("cook");
        }
    }
    
    private void DisplayDish(DishForSale dish)
    {
        GameObject cardObj = Instantiate(dishCardPrefab, dishDisplayContainer);
        Text nameText = cardObj.transform.Find("Name").GetComponent<Text>();
        Text qualityText = cardObj.transform.Find("Quality").GetComponent<Text>();
        Text priceText = cardObj.transform.Find("Price").GetComponent<Text>();
        nameText.text = dish.recipe.displayName;
        qualityText.text = $"品质: {dish.quality}";
        priceText.text = $"{dish.price}金币";
        Color qualityColor = dish.quality >= 80 ? Color.green :
            dish.quality >= 60 ? Color.yellow : Color.red;
        qualityText.color = qualityColor;
    }
    
    private void StartSales()
    {
        if (preparedDishes.Count == 0)
        {
            UIManager.Instance.ShowConfirmDialog("提示", "你还没有制作任何菜肴！", null);
            return;
        }
        var result = nightMarket.SimulateNightSales();
        resultPanel.SetActive(true);
        revenueText.text = $"总收入: {result.totalRevenue}金币";
        customerText.text = $"服务顾客: {result.totalCustomers}人";
        expText.text = $"获得经验: {result.experienceGained}";
        AudioManager.Instance?.PlaySFX("coin");
    }
}
}