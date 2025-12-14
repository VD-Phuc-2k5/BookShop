namespace BookShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangeUserIdToString : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.CartItems", "UserId", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.CartItems", "UserId", c => c.Int());
        }
    }
}
