// using System.ComponentModel.DataAnnotations.Schema;
// using Lojistas.Common.Domain.Base;
// using Lojistas.Common.Enums;
// using Microsoft.EntityFrameworkCore;

// namespace ExclusiveApi.Domain.Entities.UserContext;

// public class UserBalanceCard : Auditable, IUserCategoryState
// {
//     [ForeignKey("User")] 
//     public int UserId { get; set; }

//     public DateTime? LastVertemUpdatedBalance { get; set; }

//     public User User { get; set; } = null!;

//     [Precision(14, 2)] public decimal? AmountToUpgradeNextCategory { get; set; }

//     [Precision(14, 2)] public decimal? Points { get; set; }

//     [Precision(14, 2)] public decimal? RegionMeanPoints { get; set; }

//     [Precision(14, 2)] public decimal CurrentMonthBalance { get; set; }
//     public string RegionName { get; set; } = null!;

//     public int Id { get; set; }
    
//     [Precision(14, 2)]
//     public decimal? PercentageAverage { get; set; }

//     public UserCategoryType NextState(int categoryId)
//     {
//         var currentCategory = (UserCategoryType) Enum.ToObject(typeof(UserCategoryType), categoryId);

//         if (!Enum.IsDefined(currentCategory)) 
//         {
//             throw new ArgumentOutOfRangeException(nameof(categoryId), $"{currentCategory} is not a valid category");
//         }

//         return currentCategory switch
//         {
//             UserCategoryType.Classic => UserCategoryType.Gold,
//             UserCategoryType.Gold => UserCategoryType.Platinum,
//             UserCategoryType.Platinum => UserCategoryType.Black,
//             _ => currentCategory
//         };
//     }
// }

// public interface IUserCategoryState
// {
//     UserCategoryType NextState(int categoryId);
// }