namespace BookShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveRequiredDescription : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Genres", "Description", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Genres", "Description", c => c.String(nullable: false));
        }
    }
}
