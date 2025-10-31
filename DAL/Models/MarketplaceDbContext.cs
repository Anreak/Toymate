using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace DAL.Models;

public partial class MarketplaceDbContext : DbContext
{
    public MarketplaceDbContext()
    {
    }

    public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Blacklistedentry> Blacklistedentries { get; set; }

    public virtual DbSet<Cartitem> Cartitems { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Chatconversation> Chatconversations { get; set; }

    public virtual DbSet<Chatmessage> Chatmessages { get; set; }

    public virtual DbSet<Customerpayment> Customerpayments { get; set; }

    public virtual DbSet<Discount> Discounts { get; set; }

    public virtual DbSet<District> Districts { get; set; }

    public virtual DbSet<Internalbankdeposit> Internalbankdeposits { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderitem> Orderitems { get; set; }

    public virtual DbSet<Payout> Payouts { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Productcollection> Productcollections { get; set; }

    public virtual DbSet<Productimage> Productimages { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<Refund> Refunds { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Seller> Sellers { get; set; }

    public virtual DbSet<SellerOrder> SellerOrders { get; set; }

    public virtual DbSet<Sellerdetail> Sellerdetails { get; set; }

    public virtual DbSet<Sellerfinancial> Sellerfinancials { get; set; }

    public virtual DbSet<Sellertaxstatus> Sellertaxstatuses { get; set; }

    public virtual DbSet<Shipment> Shipments { get; set; }

    public virtual DbSet<Shoppingcart> Shoppingcarts { get; set; }

    public virtual DbSet<Supportticket> Supporttickets { get; set; }

    public virtual DbSet<Taxreport> Taxreports { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Useraddress> Useraddresses { get; set; }

    public virtual DbSet<Verificationtoken> Verificationtokens { get; set; }

    public virtual DbSet<Ward> Wards { get; set; }

//     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//         => optionsBuilder.UseMySql("server=103.90.225.114;database=marketplace_db;user=root;password=1234", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.43-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Blacklistedentry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("blacklistedentries");

            entity.HasIndex(e => e.Value, "Value").IsUnique();

            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.EntryType).HasColumnType("enum('Email','PhoneNumber','AddressLine','IPAddress')");
            entity.Property(e => e.Reason).HasColumnType("text");
        });

        modelBuilder.Entity<Cartitem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cartitems");

            entity.HasIndex(e => e.CartId, "IX_CartItems_CartId");

            entity.HasIndex(e => e.ProductId, "IX_CartItems_ProductId");

            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.PriceAtTime).HasPrecision(12, 2);

            entity.HasOne(d => d.Cart).WithMany(p => p.Cartitems)
                .HasForeignKey(d => d.CartId)
                .HasConstraintName("FK_CartItems_Carts");

            entity.HasOne(d => d.Product).WithMany(p => p.Cartitems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_CartItems_Products");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("categories");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Chatconversation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("chatconversations");

            entity.HasIndex(e => e.User1Id, "IX_ChatConversations_User1Id");

            entity.HasIndex(e => e.User2Id, "IX_ChatConversations_User2Id");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdated)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.User1).WithMany(p => p.ChatconversationUser1s)
                .HasForeignKey(d => d.User1Id)
                .HasConstraintName("FK_ChatConversations_User1");

            entity.HasOne(d => d.User2).WithMany(p => p.ChatconversationUser2s)
                .HasForeignKey(d => d.User2Id)
                .HasConstraintName("FK_ChatConversations_User2");
        });

        modelBuilder.Entity<Chatmessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("chatmessages");

            entity.HasIndex(e => e.ConversationId, "IX_ChatMessages_ConversationId");

            entity.HasIndex(e => e.SenderId, "IX_ChatMessages_SenderId");

            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.SentAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Chatmessages)
                .HasForeignKey(d => d.ConversationId)
                .HasConstraintName("FK_ChatMessages_Conversations");

            entity.HasOne(d => d.Sender).WithMany(p => p.Chatmessages)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK_ChatMessages_Sender");
        });

        modelBuilder.Entity<Customerpayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("customerpayments");

            entity.HasIndex(e => e.OrderId, "IX_CustomerPayments_OrderId");

            entity.HasIndex(e => e.UserId, "IX_CustomerPayments_UserId");

            entity.Property(e => e.Amount).HasPrecision(15, 2);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasColumnType("enum('Cash','BankTransfer')");
            entity.Property(e => e.ProofOfPaymentUrl).HasMaxLength(255);
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','Completed','Failed','Refund')");
            entity.Property(e => e.TransactionReference).HasMaxLength(255);

            entity.HasOne(d => d.Order).WithMany(p => p.Customerpayments)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerPayments_Orders");

            entity.HasOne(d => d.User).WithMany(p => p.Customerpayments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerPayments_Users");
        });

        modelBuilder.Entity<Discount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("discounts");

            entity.HasIndex(e => e.Code, "Code").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.DiscountType).HasColumnType("enum('Percentage','FixedAmount','FreeShipping')");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.MinimumOrderAmount).HasPrecision(12, 2);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Value).HasPrecision(12, 2);
        });

        modelBuilder.Entity<District>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("districts");

            entity.HasIndex(e => e.ProvinceId, "IX_Districts_ProvinceId");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.HasOne(d => d.Province).WithMany(p => p.Districts)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Districts_Provinces");
        });

        modelBuilder.Entity<Internalbankdeposit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("internalbankdeposits");

            entity.HasIndex(e => e.DepositedById, "IX_InternalBankDeposits_UserId");

            entity.Property(e => e.Amount).HasPrecision(15, 2);
            entity.Property(e => e.BankReference).HasMaxLength(255);
            entity.Property(e => e.DepositDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','Completed')");

            entity.HasOne(d => d.DepositedBy).WithMany(p => p.Internalbankdeposits)
                .HasForeignKey(d => d.DepositedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InternalBankDeposits_Users");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("orders");

            entity.HasIndex(e => e.ShippingAddressId, "IX_Orders_ShippingAddressId");

            entity.HasIndex(e => e.UserId, "IX_Orders_UserId");

            entity.Property(e => e.DiscountAmountApplied).HasPrecision(12, 2);
            entity.Property(e => e.DiscountCodeApplied).HasMaxLength(50);
            entity.Property(e => e.FinalAmount).HasPrecision(12, 2);
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.PlatformFee).HasPrecision(12, 2);
            entity.Property(e => e.ReasonForCancelation).HasMaxLength(255);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.SubtotalAmount).HasPrecision(12, 2);
            entity.Property(e => e.TotalShippingFee).HasPrecision(12, 2);

            entity.HasOne(d => d.ShippingAddress).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ShippingAddressId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_UserAddresses");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Orders_Users");
        });

        modelBuilder.Entity<Orderitem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("orderitems");

            entity.HasIndex(e => e.SellerOrderId, "IX_OrderItems_OrderId");

            entity.HasIndex(e => e.ProductId, "IX_OrderItems_ProductId");

            entity.HasIndex(e => e.SellerId, "IX_OrderItems_SellerId");

            entity.Property(e => e.PriceAtTime).HasPrecision(12, 2);

            entity.HasOne(d => d.Product).WithMany(p => p.Orderitems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Products");

            entity.HasOne(d => d.Seller).WithMany(p => p.Orderitems)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Sellers");

            entity.HasOne(d => d.SellerOrder).WithMany(p => p.Orderitems)
                .HasForeignKey(d => d.SellerOrderId)
                .HasConstraintName("FK_OrderItems_Orders");
        });

        modelBuilder.Entity<Payout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("payouts");

            entity.HasIndex(e => e.SellerId, "IX_Payouts_SellerId");

            entity.Property(e => e.Amount).HasPrecision(15, 2);
            entity.Property(e => e.CompletionDate).HasColumnType("datetime");
            entity.Property(e => e.RequestDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','In Progress','Completed','Failed')");
            entity.Property(e => e.TransactionId).HasMaxLength(255);

            entity.HasOne(d => d.Seller).WithMany(p => p.Payouts)
                .HasForeignKey(d => d.SellerId)
                .HasConstraintName("FK_Payouts_Sellers");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("products");

            entity.HasIndex(e => e.CategoryId, "IX_Products_CategoryId");

            entity.HasIndex(e => e.SellerId, "IX_Products_SellerId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.IsAvailable)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.IsBanned).HasColumnName("isBanned");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Price).HasPrecision(12, 2);
            entity.Property(e => e.Weight).HasPrecision(12, 2);

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Categories");

            entity.HasOne(d => d.Seller).WithMany(p => p.Products)
                .HasForeignKey(d => d.SellerId)
                .HasConstraintName("FK_Products_Sellers");
        });

        modelBuilder.Entity<Productcollection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productcollections");

            entity.HasIndex(e => e.SellerId, "IX_ProductCollections_SellerId");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Name).HasMaxLength(255);

            entity.HasOne(d => d.Seller).WithMany(p => p.Productcollections)
                .HasForeignKey(d => d.SellerId)
                .HasConstraintName("FK_ProductCollections_Sellers");

            entity.HasMany(d => d.Products).WithMany(p => p.Collections)
                .UsingEntity<Dictionary<string, object>>(
                    "Productcollectionitem",
                    r => r.HasOne<Product>().WithMany()
                        .HasForeignKey("ProductId")
                        .HasConstraintName("FK_ProductCollectionItems_Products"),
                    l => l.HasOne<Productcollection>().WithMany()
                        .HasForeignKey("CollectionId")
                        .HasConstraintName("FK_ProductCollectionItems_Collections"),
                    j =>
                    {
                        j.HasKey("CollectionId", "ProductId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("productcollectionitems");
                        j.HasIndex(new[] { "ProductId" }, "IX_ProductCollectionItems_ProductId");
                    });
        });

        modelBuilder.Entity<Productimage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productimages");

            entity.HasIndex(e => e.ProductId, "IX_ProductImages_ProductId");

            entity.Property(e => e.ImageUrl).HasMaxLength(255);

            entity.HasOne(d => d.Product).WithMany(p => p.Productimages)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_ProductImages_Products");
        });

        modelBuilder.Entity<Province>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("provinces");

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Refund>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("refunds");

            entity.HasIndex(e => e.OrderId, "IX_Refunds_OrderId");

            entity.HasIndex(e => e.UserId, "IX_Refunds_UserId");

            entity.Property(e => e.Amount).HasPrecision(15, 2);
            entity.Property(e => e.CompletionDate).HasColumnType("datetime");
            entity.Property(e => e.Reason).HasColumnType("text");
            entity.Property(e => e.RefundTransactionId).HasMaxLength(255);
            entity.Property(e => e.RequestDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','Approved','Rejected','Completed')");

            entity.HasOne(d => d.Order).WithMany(p => p.Refunds)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_refunds_sellerorderId");

            entity.HasOne(d => d.User).WithMany(p => p.Refunds)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Refunds_Users");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("reviews");

            entity.HasIndex(e => e.UserId, "IX_Reviews_UserId");

            entity.HasIndex(e => new { e.ProductId, e.UserId }, "UK_Reviews_Product_User").IsUnique();

            entity.Property(e => e.Comment).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Product).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_Reviews_Products");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Reviews_Users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("sellers");

            entity.HasIndex(e => e.UserId, "IX_Sellers_UserId").IsUnique();

            entity.HasIndex(e => e.ShopName, "ShopName").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.PinHash).HasMaxLength(255);
            entity.Property(e => e.PinSalt).HasMaxLength(255);
            entity.Property(e => e.ReceiptEmail).HasMaxLength(255);
            entity.Property(e => e.TaxNumber).HasMaxLength(50);

            entity.HasOne(d => d.User).WithOne(p => p.Seller)
                .HasForeignKey<Seller>(d => d.UserId)
                .HasConstraintName("FK_Sellers_Users");
        });

        modelBuilder.Entity<SellerOrder>(entity =>
        {
            entity.ToTable("sellerorders");
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.ParentOrderId, "ParentOrderId");

            entity.HasIndex(e => e.SellerId, "SellerId");

            entity.Property(e => e.ConfirmedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.NetPayoutAmount).HasPrecision(10, 2);
            entity.Property(e => e.SellerOrderStatus)
                .HasMaxLength(50)
                .HasDefaultValueSql("'PendingConfirmation'");
            entity.Property(e => e.ShippingFee).HasPrecision(10, 2);
            entity.Property(e => e.TaxAmount).HasPrecision(12, 2);
            entity.Property(e => e.TotalSellerAmount).HasPrecision(10, 2);

            entity.HasOne(d => d.ParentOrder).WithMany(p => p.SellerOrders)
                .HasForeignKey(d => d.ParentOrderId)
                .HasConstraintName("SellerOrders_ibfk_1");

            entity.HasOne(d => d.Seller).WithMany(p => p.SellerOrders)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SellerOrders_ibfk_2");
        });

        modelBuilder.Entity<Sellerdetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("sellerdetails");

            entity.Property(e => e.CitizenIdNumberEncrypted).HasColumnName("CitizenIdNumber");
            entity.Property(e => e.BankCodeEncrypted).HasColumnName("BankCode");
            entity.Property(e => e.BankAccountNumberEncrypted).HasColumnName("BankAccountNumber");

            entity.HasIndex(e => e.BusinessAddressId, "BusinessAddressId").IsUnique();

            entity.HasIndex(e => e.CitizenIdNumberEncrypted, "CitizenIdNumber").IsUnique();

            entity.HasIndex(e => e.SellerId, "SellerId").IsUnique();

            entity.Property(e => e.BankAccountNumberEncrypted).HasMaxLength(255);
            entity.Property(e => e.BankCodeEncrypted).HasMaxLength(255);

            entity.Property(e => e.BusinessLicenseUrl).HasMaxLength(255);
            entity.Property(e => e.CitizenIdBackUrl).HasMaxLength(255);
            entity.Property(e => e.CitizenIdFrontUrl).HasMaxLength(255);
            entity.Property(e => e.IsVerified).HasDefaultValueSql("'0'");
            entity.Property(e => e.LastUpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.SellerType)
                .HasDefaultValueSql("'Individual'")
                .HasColumnType("enum('Individual','HouseholdBusiness','Business')");

            entity.HasOne(d => d.BusinessAddress).WithOne(p => p.Sellerdetail)
                .HasForeignKey<Sellerdetail>(d => d.BusinessAddressId)
                .HasConstraintName("FK_SellerDetails_UserAddresses");

            entity.HasOne(d => d.Seller).WithOne(p => p.Sellerdetail)
                .HasForeignKey<Sellerdetail>(d => d.SellerId)
                .HasConstraintName("FK_SellerDetails_Sellers");
        });

        modelBuilder.Entity<Sellerfinancial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("sellerfinancials");

            entity.HasIndex(e => e.SellerId, "SellerId").IsUnique();

            entity.Property(e => e.CurrentBalance).HasPrecision(15, 2);
            entity.Property(e => e.LastUpdated)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.YtdRevenue)
                .HasPrecision(15, 2)
                .HasColumnName("YTD_Revenue");

            entity.HasOne(d => d.Seller).WithOne(p => p.Sellerfinancial)
                .HasForeignKey<Sellerfinancial>(d => d.SellerId)
                .HasConstraintName("FK_SellerFinancials_Sellers");
        });

        modelBuilder.Entity<Sellertaxstatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("sellertaxstatus");

            entity.HasIndex(e => e.SellerId, "SellerId").IsUnique();

            entity.Property(e => e.IsTaxApplicable).HasComment("Cờ hiệu cho biết người bán có phải chịu thuế không (doanh thu > 100 triệu).");
            entity.Property(e => e.LastUpdated)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.YtdTaxableRevenue)
                .HasPrecision(15, 2)
                .HasComment("Tổng doanh thu chịu thuế lũy kế trong năm dương lịch.")
                .HasColumnName("YTD_TaxableRevenue");

            entity.HasOne(d => d.Seller).WithOne(p => p.Sellertaxstatus)
                .HasForeignKey<Sellertaxstatus>(d => d.SellerId)
                .HasConstraintName("FK_SellerTaxStatus_Sellers");
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("shipments");

            entity.HasIndex(e => e.SellerOrderId, "IX_Shipments_OrderId").IsUnique();

            entity.HasIndex(e => e.TrackingCode, "TrackingCode").IsUnique();

            entity.Property(e => e.Carrier)
                .HasMaxLength(100)
                .HasComment("Tên đơn vị vận chuyển");
            entity.Property(e => e.Notes).HasColumnType("text");
            entity.Property(e => e.PickDate).HasMaxLength(255);
            entity.Property(e => e.ReceiveDate).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.SellerOrder).WithOne(p => p.Shipment)
                .HasForeignKey<Shipment>(d => d.SellerOrderId)
                .HasConstraintName("shipments_ibfk_1");
        });

        modelBuilder.Entity<Shoppingcart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("shoppingcarts");

            entity.HasIndex(e => e.UserId, "IX_ShoppingCarts_UserId").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdated)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.User).WithOne(p => p.Shoppingcart)
                .HasForeignKey<Shoppingcart>(d => d.UserId)
                .HasConstraintName("FK_ShoppingCarts_Users");
        });

        modelBuilder.Entity<Supportticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("supporttickets");

            entity.HasIndex(e => e.UserId, "IX_SupportTickets_UserId");

            entity.Property(e => e.ClosedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Open'")
                .HasColumnType("enum('Open','In Progress','Closed')");
            entity.Property(e => e.Subject).HasMaxLength(255);

            entity.HasOne(d => d.User).WithMany(p => p.Supporttickets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_SupportTickets_Users");
        });

        modelBuilder.Entity<Taxreport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("taxreports");

            entity.HasIndex(e => e.SellerId, "IX_TaxReports_SellerId");

            entity.Property(e => e.GrossRevenue).HasPrecision(15, 2);
            entity.Property(e => e.ReportDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ReportPeriod).HasMaxLength(20);
            entity.Property(e => e.TaxCollected).HasPrecision(15, 2);

            entity.HasOne(d => d.Seller).WithMany(p => p.Taxreports)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaxReports_Sellers");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("transactions");

            entity.HasIndex(e => e.SellerOrdersId, "IX_Transactions_OrderId");

            entity.HasIndex(e => e.SellerId, "IX_Transactions_SellerId");

            entity.Property(e => e.Amount).HasPrecision(15, 2);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.NetSellerAmount).HasPrecision(15, 2);
            entity.Property(e => e.PaymentGatewayRef).HasMaxLength(255);
            entity.Property(e => e.PlatformFee).HasPrecision(15, 2);
            entity.Property(e => e.TaxAmount).HasPrecision(15, 2);
            entity.Property(e => e.TransactionType).HasColumnType("enum('Payment','Refund','Payout')");

            entity.HasOne(d => d.Seller).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transactions_Sellers");

            entity.HasOne(d => d.SellerOrders).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.SellerOrdersId)
                .HasConstraintName("FK_Transactions_Orders");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.Property(e => e.PhoneNumberEncrypted).HasColumnName("PhoneNumber");
            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PasswordSalt).HasMaxLength(255);
            entity.Property(e => e.PhoneNumberEncrypted).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "Userrole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_UserRoles_Roles"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("FK_UserRoles_Users"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("userroles");
                        j.HasIndex(new[] { "RoleId" }, "IX_UserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<Useraddress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("useraddresses");

            entity.Property(e => e.AddressLineEncrypted).HasColumnName("AddressLine");
            entity.Property(e => e.RecipientNameEncrypted).HasColumnName("RecipientName");
            entity.Property(e => e.RecipientPhoneNumberEncrypted).HasColumnName("RecipientPhoneNumber");

            entity.HasIndex(e => e.DistrictId, "FK_UserAddresses_Districts");

            entity.HasIndex(e => e.WardId, "FK_UserAddresses_Wards");

            entity.HasIndex(e => new { e.ProvinceId, e.DistrictId, e.WardId }, "IX_UserAddresses_Region");

            entity.HasIndex(e => e.UserId, "IX_UserAddresses_UserId");

            entity.Property(e => e.AddressLineEncrypted).HasMaxLength(255);
            entity.Property(e => e.RecipientNameEncrypted).HasMaxLength(255);
            entity.Property(e => e.RecipientPhoneNumberEncrypted).HasMaxLength(255);

            entity.Property(e => e.AddressType)
                .HasDefaultValueSql("'Shipping'")
                .HasColumnType("enum('Shipping','Billing','Business')");
            entity.Property(e => e.PickDate).HasMaxLength(255);
            entity.Property(e => e.ReceiveDate).HasMaxLength(255);
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.District).WithMany(p => p.Useraddresses)
                .HasForeignKey(d => d.DistrictId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserAddresses_Districts");

            entity.HasOne(d => d.Province).WithMany(p => p.Useraddresses)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserAddresses_Provinces");

            entity.HasOne(d => d.User).WithMany(p => p.Useraddresses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserAddresses_Users");

            entity.HasOne(d => d.Ward).WithMany(p => p.Useraddresses)
                .HasForeignKey(d => d.WardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserAddresses_Wards");
        });

        modelBuilder.Entity<Verificationtoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("verificationtokens");

            entity.HasIndex(e => e.UserId, "IX_VerificationTokens_UserId");

            entity.HasIndex(e => e.Token, "UK_VerificationTokens_Token").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime");
            entity.Property(e => e.TokenType).HasColumnType("enum('EmailVerification','PasswordReset')");

            entity.HasOne(d => d.User).WithMany(p => p.Verificationtokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_VerificationTokens_Users");
        });

        modelBuilder.Entity<Ward>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("wards");

            entity.HasIndex(e => e.DistrictId, "IX_Wards_DistrictId");

            entity.Property(e => e.Name).HasMaxLength(255);

            entity.HasOne(d => d.District).WithMany(p => p.Wards)
                .HasForeignKey(d => d.DistrictId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Wards_Districts");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
