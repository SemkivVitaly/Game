using UnityEngine;
using TMPro; // Use TextMeshPro
using System.Collections.Generic;
using UnityEngine.Assertions;

public class RestaurantUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject restaurantPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject staffPanel;
    [SerializeField] private GameObject financesPanel;
    
    private List<GameObject> allPanels;

    [Header("Restaurant Info Display")]
    [SerializeField] private TextMeshProUGUI restaurantNameText;
    [SerializeField] private TextMeshProUGUI restaurantLevelText;
    [SerializeField] private TextMeshProUGUI restaurantReputationText;
    [SerializeField] private TextMeshProUGUI restaurantMoneyText;
    [SerializeField] private TextMeshProUGUI restaurantCustomersText;

    [Header("Upgrade Costs")]
    [SerializeField] private int restaurantUpgradeCost = 1000;
    [SerializeField] private int kitchenUpgradeCost = 500;
    [SerializeField] private int seatingUpgradeCost = 300;
    [SerializeField] private int staffHireCost = 200;

    [Header("References")]
    [SerializeField] private RestaurantManager restaurantManager;

    private void Awake()
    {
        // Assert ensures that critical dependencies are set in the editor.
        // This will pause the editor with a clear error if a reference is missing.
        Assert.IsNotNull(restaurantManager, $"{nameof(restaurantManager)} is not assigned on {gameObject.name}.");
        Assert.IsNotNull(restaurantPanel, $"{nameof(restaurantPanel)} is not assigned.");
        Assert.IsNotNull(menuPanel, $"{nameof(menuPanel)} is not assigned.");
        Assert.IsNotNull(staffPanel, $"{nameof(staffPanel)} is not assigned.");
        Assert.IsNotNull(financesPanel, $"{nameof(financesPanel)} is not assigned.");
        Assert.IsNotNull(restaurantNameText, $"{nameof(restaurantNameText)} is not assigned.");
        // ... add asserts for other text fields as needed.
        
        // Initialize a list of all panels for easier management.
        allPanels = new List<GameObject> { restaurantPanel, menuPanel, staffPanel, financesPanel };
    }

    private void OnEnable()
    {
        // Subscribe to the event when this UI object is enabled.
        if (restaurantManager != null)
        {
            restaurantManager.OnDataUpdated += UpdateAllUI;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks and errors when the object is disabled or destroyed.
        if (restaurantManager != null)
        {
            restaurantManager.OnDataUpdated -= UpdateAllUI;
        }
    }

    private void Start()
    {
        // Show the main panel and perform an initial UI update.
        ShowRestaurantPanel();
    }

    #region Panel Navigation
    // These methods are now simple one-liners, intended for use by UI buttons.
    public void ShowRestaurantPanel() => SetActivePanel(restaurantPanel);
    public void ShowMenuPanel() => SetActivePanel(menuPanel);
    public void ShowStaffPanel() => SetActivePanel(staffPanel);
    public void ShowFinancesPanel() => SetActivePanel(financesPanel);

    /// <summary>
    /// Deactivates all panels and activates the specified one.
    /// </summary>
    private void SetActivePanel(GameObject panelToShow)
    {
        foreach (var panel in allPanels)
        {
            // Set panel active state without causing a null reference if a panel is null.
            panel?.SetActive(panel == panelToShow);
        }
        // Always update UI when switching to the main panel.
        if (panelToShow == restaurantPanel)
        {
            UpdateAllUI();
        }
    }
    #endregion

    #region UI Updates
    /// <summary>
    /// Updates all restaurant information text elements.
    /// This is now called by an event, not every frame.
    /// </summary>
    private void UpdateAllUI()
    {
        if (restaurantManager?.restaurantData == null) return;
        var data = restaurantManager.restaurantData;
        restaurantNameText.text = data.restaurantName;
        // Using SetText is slightly more performant with TMP for values that change frequently.
        restaurantLevelText.SetText($"Уровень: {data.level}");
        restaurantReputationText.SetText($"Репутация: {data.reputation}");
        // "C0" formats the number as currency with no decimal places.
        restaurantMoneyText.SetText($"Деньги: {data.money:C0}");
        restaurantCustomersText.SetText($"Клиенты: {data.servedCustomersToday}/{data.maxCustomersPerDay}");
    }
    #endregion

    #region Button Actions
    public void OnUpgradeRestaurantClicked()
    {
        AttemptPurchase(
            restaurantUpgradeCost,
            () => restaurantManager.UpgradeRestaurant(),
            "Улучшение ресторана!"
        );
    }

    public void OnUpgradeKitchenClicked()
    {
        AttemptPurchase(
            kitchenUpgradeCost,
            () => { /* restaurantManager.UpgradeKitchen(); */ }, // TODO: Implement in RestaurantManager
            "Улучшение кухни!"
        );
    }

    public void OnUpgradeSeatingClicked()
    {
        AttemptPurchase(
            seatingUpgradeCost,
            () => { /* restaurantManager.UpgradeSeating(); */ }, // TODO: Implement in RestaurantManager
            "Увеличение мест!"
        );
    }

    public void OnHireStaffClicked()
    {
        AttemptPurchase(
            staffHireCost,
            () => { /* restaurantManager.HireStaff(); */ }, // TODO: Implement in RestaurantManager
            "Наём сотрудника!"
        );
    }

    /// <summary>
    /// A generic helper method to handle purchase/upgrade logic.
    /// </summary>
    /// <param name="cost">The cost of the action.</param>
    /// <param name="onSuccessAction">The action to perform on successful purchase.</param>
    /// <param name="actionName">A user-friendly name for the action for notifications.</param>
    private void AttemptPurchase(int cost, System.Action onSuccessAction, string actionName)
    {
        if (restaurantManager.restaurantData.money >= cost)
        {
            restaurantManager.SpendMoney(cost);
            onSuccessAction?.Invoke();
            
            NotificationSystem.Instance?.ShowNotification(
                actionName,
                $"{actionName} успешно выполнено!",
                NotificationSystem.NotificationType.Success,
                3f
            );
            UpdateAllUI();
        }
        else
        {
            NotificationSystem.Instance?.ShowNotification(
                "Недостаточно денег!",
                $"Нужно {cost:C0} для {actionName.ToLower()}",
                NotificationSystem.NotificationType.Error,
                3f
            );
        }
    }
    #endregion
}