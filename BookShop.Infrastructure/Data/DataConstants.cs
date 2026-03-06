using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShop.Infrastructure.Data
{
    public static class DataConstants
    {
        public const int BookTitleMinLength = 3;
        public const int BookTitleMaxLength = 30;

        public const int BookDescriptionMinLength = 20;
        public const int BookDescriptionMaxLength = 500;

        public const int PenColorMinLength = 3;
        public const int PenColorMaxLength = 10;

        public const int PenManufacturerMinLength = 10;
        public const int PenManufacturerMaxLength = 40;

        public const double PenMinInkCapacity = 20;
        public const double PenMaxInkCapacity = 70;

        public const int PaperSizeMinLength = 2;
        public const int PaperSizeMaxLength = 2;

        public const int PaperColorMinLength = 3;
        public const int PaperColorMaxLength = 10;

        public const int PaperManufacturerMinLength = 10;
        public const int PaperManufacturerMaxLength = 40;

        public const int ContactMessageTitleMinLength = 5;
		public const int ContactMessageTitleMaxLength = 40;

        public const int ContactMessageDescriptionMinLength = 30;
		public const int ContactMessageDescriptionMaxLength = 600;
        
        public const int ContactMessageSenderNameMinLength = 3;
		public const int ContactMessageSenderNameMaxLength = 20;

        public const string AdminRole = "Administrator";

        public const string EditBookId = "EditBookId";
        public const string EditBookAuthorId = "EditBookAuthorId";
        public const string DeleteBookId = "DeleteBookId";
        public const string BuyBookId = "BuyBookId";
        public const string SellBookId = "SellBookId";

        public const string EditPenOwnerId = "EditPenOwnerId";
        public const string EditPenId = "EditPenId";
        public const string DeletePenId = "DeletePenId";
        public const string BuyPenId = "BuyPenId";
        public const string SellPenId = "SellPenId";

        public const string EditPaperId = "EditPaperId";
        public const string EditPaperOwnerId = "EditPaperOwnerId";
        public const string DeletePaperId = "DeletePaperId";
        public const string BuyPaperId = "BuyPaperId";
        public const string SellPaperId = "SellPaperId";

        public const string DeleteContactMessageId = "DeleteContactMessageId";
    }
}
