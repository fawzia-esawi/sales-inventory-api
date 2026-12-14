namespace SalesInventory.Api.Authorization;

public static class PermissionCodes
{
    public const string CashierAccess = "CASHIER_ACCESS";
    public const string InvoiceCreate = "INVOICE_CREATE";
    public const string InvoiceViewOwn = "INVOICE_VIEW_OWN";
    public const string InvoiceViewAll = "INVOICE_VIEW_ALL";
    public const string ShiftManageOwn = "SHIFT_MANAGE_OWN";
    public const string ShiftViewAll = "SHIFT_VIEW_ALL";
    public const string InventoryAccess = "INVENTORY_ACCESS";
    public const string ProductCreate = "PRODUCT_CREATE";
    public const string ProductEdit = "PRODUCT_EDIT";
    public const string ProductToggleActive = "PRODUCT_TOGGLE_ACTIVE";
    public const string StockAdjust = "STOCK_ADJUST";
    public const string LowStockAlertView = "LOW_STOCK_ALERT_VIEW";
    public const string CategoryManage = "CATEGORY_MANAGE";
    public const string UserView = "USER_VIEW";
    public const string UserManage = "USER_MANAGE";
    public const string PermissionManage = "PERMISSION_MANAGE";
    public const string ActivityLogView = "ACTIVITY_LOG_VIEW";
    public const string DiscountManage = "DISCOUNT_MANAGE";
}