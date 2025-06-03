namespace CMS.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateContactField : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Agencies", "SecondaryContact", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Agencies", "SecondaryContact", c => c.String());
        }
    }
}
