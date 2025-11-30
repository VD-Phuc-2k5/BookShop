namespace BookShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddFieldCreateAt : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Books", "CreatedAt", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Books", "CreatedAt");
        }
    }
}
