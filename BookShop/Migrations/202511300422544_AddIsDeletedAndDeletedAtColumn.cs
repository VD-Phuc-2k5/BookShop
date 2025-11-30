namespace BookShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddIsDeletedAndDeletedAtColumn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Books", "IsDeleted", c => c.Boolean(nullable: false));
            AddColumn("dbo.Books", "DeletedAt", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Books", "DeletedAt");
            DropColumn("dbo.Books", "IsDeleted");
        }
    }
}
