namespace BookShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveSessionIdFromCartItem : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.CartItems", "UserId", c => c.String(nullable: false));
            DropColumn("dbo.CartItems", "SessionId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.CartItems", "SessionId", c => c.String(nullable: false));
            AlterColumn("dbo.CartItems", "UserId", c => c.String());
        }
    }
}
