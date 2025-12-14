namespace BookShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveOrderCode : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Orders", "OrderCode");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Orders", "OrderCode", c => c.String(nullable: false, maxLength: 50));
        }
    }
}
