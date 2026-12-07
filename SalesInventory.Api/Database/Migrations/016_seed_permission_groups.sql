START TRANSACTION;

INSERT INTO PermissionGroups (Id, Name, Description) VALUES
    (1, 'Cashier Permissions Group',   'Cashier screen, invoices and own shifts'),
    (2, 'Inventory Permissions Group', 'Inventory, products, stock and categories'),
    (3, 'Administration Group',        'Users, permissions, discount rules, shifts overview and activity log');

-- INVOICE_VIEW_ALL (4) is admin-only and is not part of any group.
-- It is granted directly to the admin account when that account is seeded.
INSERT INTO PermissionGroupPermissions (GroupId, PermissionId) VALUES
    (1, 1), (1, 2), (1, 3), (1, 6),
    (2, 10), (2, 11), (2, 12), (2, 13), (2, 14), (2, 15), (2, 16),
    (3, 7), (3, 30), (3, 31), (3, 32), (3, 33), (3, 34);

COMMIT;