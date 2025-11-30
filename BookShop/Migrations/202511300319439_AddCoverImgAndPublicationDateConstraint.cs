namespace BookShop.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCoverImgAndPublicationDateConstraint : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Books", "CoverImageUrl", c => c.String(nullable: false));
            AlterColumn("dbo.Books", "PublicationDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Books", "PublicationDate", c => c.DateTime());
            AlterColumn("dbo.Books", "CoverImageUrl", c => c.String());
        }
    }
}
