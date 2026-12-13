using System.Collections.Generic;
using UnityEngine;
using System;

public class CustomerManager : MonoBehaviour
{
    public event Action OnMoveSelectedCustomer;

    [SerializeField] private ClockManager clockManager;

    [SerializeField] private List<CustomerData> customerDatas = new();
    public List<DishData> dishDatas = new();
    public DishData wrongCooking;

    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private Transform customerParent;

    private List<CustomerInstance> customerInstances = new();
    
    private int curCursorIndex = -1;
    private bool canSelectCustomers = true;

    private void Update()
    {
        if (!canSelectCustomers ||customerInstances.Count == 0) return;

        if (Input.GetKeyDown(KeyCode.LeftArrow)) MoveCursor(-1);
        else if (Input.GetKeyDown(KeyCode.RightArrow)) MoveCursor(1);

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) SelectCustomer();
    }

    public void SetStoreInputEnabled(bool enabled)
    {
        canSelectCustomers = enabled;
    }

    // 손님 방향표로 선택 (커서 이동)
    private void MoveCursor(int direction)
    {
        int nextIndex = Mathf.Clamp(curCursorIndex + direction, 0, customerInstances.Count-1);
        Debug.Log("nextIndex");
        if (curCursorIndex == nextIndex) return;

        curCursorIndex = nextIndex;
        RefreshCursor();
    }

    // Enter 하면 손님 선택
    private void SelectCustomer()
    {
        if (customerInstances[curCursorIndex].isEndedOrderTexts)
        {   
            customerInstances[curCursorIndex].TakeOrder();
            return;
        }
        customerInstances[curCursorIndex].PlayOrderTexts();
    }

    private void RemoveCustomer(CustomerInstance customer)
    {
        int removeIndex = customerInstances.IndexOf(customer);
        if (removeIndex < 0) return;

        customerInstances.RemoveAt(removeIndex);

        if (customerInstances.Count == 0) curCursorIndex = -1;
        else if (removeIndex < curCursorIndex) curCursorIndex--;
        else if (curCursorIndex >= customerInstances.Count) curCursorIndex = customerInstances.Count -1;

        RefreshCursor();
    }

    private void RefreshCursor()
    {
        for (int i = 0; i < customerInstances.Count; i++)
        {
            if (curCursorIndex == i) customerInstances[i].Refresh(true);
            else customerInstances[i].Refresh(false);
        }
    }

    private void OnEnable()
    {
        clockManager.OnHourPassed += EnterCustomer;
    }

    private void EnterCustomer()
    {
        if (customerInstances.Count >= 3) return;

        GameObject instance = Instantiate(customerPrefab, customerParent);
        CustomerInstance Instance = instance.GetComponent<CustomerInstance>();

        customerInstances.Add(Instance);

        CustomerData cData = customerDatas[UnityEngine.Random.Range(0, customerDatas.Count)];
        DishData dData = dishDatas[UnityEngine.Random.Range(0, dishDatas.Count)];
        Instance.EnterCustomer(cData, dData);
        Instance.OnCustomerRemoved += () => RemoveCustomer(Instance);
    }

    private DishData randomSelectDish()
    {
        int roll = UnityEngine.Random.Range(0,100);

        int selectedLevel;

        if (roll < 40)      selectedLevel = 1;
        else if (roll < 80) selectedLevel = 2;
        else                selectedLevel = 3;

        List<DishData> dishAtLevel = dishDatas.FindAll(dish => dish.level == selectedLevel);

        return dishAtLevel[UnityEngine.Random.Range(0, dishAtLevel.Count)];
    }

}
