//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.EntityFrameworkCore;
//using WebGiayOnline.Data;
//using WebGiayOnline.Models;   // chỉnh namespace nếu khác

//public static class DatasetExporter
//{
//    private const double TrainRatio = 0.8;
//    private const double ValRatio = 0.1;  // còn lại là test

//    public static void ExportDataset(
//        ApplicationDbContext db,       // DbContext của bạn – đổi tên nếu khác
//        IWebHostEnvironment env,       // để lấy WebRootPath
//        string datasetRootPath         // ví dụ: @"D:\MLDataset_Jordan"
//    )
//    {
//        if (!Directory.Exists(datasetRootPath))
//        {
//            Directory.CreateDirectory(datasetRootPath);
//        }

//        string trainRoot = Path.Combine(datasetRootPath, "train");
//        string valRoot = Path.Combine(datasetRootPath, "val");
//        string testRoot = Path.Combine(datasetRootPath, "test");

//        Directory.CreateDirectory(trainRoot);
//        Directory.CreateDirectory(valRoot);
//        Directory.CreateDirectory(testRoot);

//        string csvPath = Path.Combine(datasetRootPath, "labels.csv");
//        using var writer = new StreamWriter(csvPath);
//        writer.WriteLine("image_path,product_group_id,class_name,split");

//        string webRootPath = env.WebRootPath;   // wwwroot
//        var rand = new Random();

//        // 👉 LẤY DỮ LIỆU TỪ GIAY -> PRODUCTGROUP + PRODUCTIMAGES
//        // 1) Lấy dữ liệu từ DB ra bộ nhớ trước
//        var giayList = db.Giays
//            .Include(g => g.ProductGroup)
//            .Include(g => g.ProductImages)
//            .AsNoTracking()
//            .ToList();

//        // 2) GroupBy + Select làm trên C# (client-side) nên không còn lỗi translate
//        var groups = giayList
//            .Where(g => g.ProductGroupId != null)
//            .GroupBy(g => new
//            {
//                g.ProductGroupId,
//                GroupName = g.ProductGroup != null ? g.ProductGroup.GroupName : "Unknown"
//            })
//            .Select(grp => new
//            {
//                ProductGroupId = grp.Key.ProductGroupId!.Value,
//                grp.Key.GroupName,
//                ImageUrls = grp
//                    .Select(g => g.ImageUrl)
//                    .Concat(
//                        grp.SelectMany(g => g.ProductImages
//                            .Select(pi => pi.ImageUrl))
//                    )
//                    .Where(u => !string.IsNullOrWhiteSpace(u)) // lọc null/rỗng luôn ở đây
//                    .Distinct()
//                    .ToList()
//            })
//            .ToList();

//        //var groups = db.Giays
//        //    .Include(g => g.ProductGroup)
//        //    .Include(g => g.ProductImages)
//        //    .AsNoTracking()
//        //    .GroupBy(g => new
//        //    {
//        //        g.ProductGroupId,
//        //        GroupName = g.ProductGroup != null ? g.ProductGroup.GroupName : "Unknown"
//        //    })
//        //    .Select(grp => new
//        //    {
//        //        ProductGroupId = grp.Key.ProductGroupId ?? 0,
//        //        grp.Key.GroupName,
//        //        ImageUrls = grp
//        //            .Select(g => g.ImageUrl) // ảnh chính của Giay
//        //            .Concat(
//        //                grp.SelectMany(g => g.ProductImages
//        //                    .Select(pi => pi.ImageUrl)) // ảnh phụ
//        //            )
//        //    })
//        //    .ToList();

//        foreach (var pg in groups)
//        {
//            // gom lại, loại null, trùng
//            var imageUrls = pg.ImageUrls
//                .Where(u => !string.IsNullOrWhiteSpace(u))
//                .Distinct()
//                .ToList();                 // giờ là List<string>

//            if (imageUrls.Count == 0)
//                continue;

//            // xáo trộn
//            imageUrls = imageUrls.OrderBy(_ => rand.Next()).ToList();

//            int total = imageUrls.Count;
//            int trainCount = Math.Max(1, (int)Math.Round(total * TrainRatio));
//            int valCount = (int)Math.Round(total * ValRatio);
//            int testCount = total - trainCount - valCount;
//            if (testCount < 0) testCount = 0;

//            string folderName = $"PG_{pg.ProductGroupId:D3}_{Slugify(pg.GroupName)}";

//            string trainFolder = Path.Combine(trainRoot, folderName);
//            string valFolder = Path.Combine(valRoot, folderName);
//            string testFolder = Path.Combine(testRoot, folderName);

//            Directory.CreateDirectory(trainFolder);
//            Directory.CreateDirectory(valFolder);
//            Directory.CreateDirectory(testFolder);

//            int index = 0;

//            void CopyAndLog(string split, string destFolder, int count)
//            {
//                for (int i = 0; i < count && index < total; i++, index++)
//                {
//                    string relativeUrl = imageUrls[index].TrimStart('/', '\\');
//                    string sourcePath = Path.Combine(webRootPath, relativeUrl.Replace("/", "\\"));

//                    if (!File.Exists(sourcePath))
//                        continue; // file ko tồn tại thì bỏ

//                    string fileName = Path.GetFileName(sourcePath);
//                    string destPath = Path.Combine(destFolder, fileName);

//                    if (File.Exists(destPath))
//                    {
//                        string ext = Path.GetExtension(fileName);
//                        string name = Path.GetFileNameWithoutExtension(fileName);
//                        destPath = Path.Combine(destFolder, $"{name}_{Guid.NewGuid():N}{ext}");
//                    }

//                    File.Copy(sourcePath, destPath, overwrite: false);

//                    string relativeDest = Path.GetRelativePath(datasetRootPath, destPath)
//                        .Replace("\\", "/");

//                    string className = Slugify(pg.GroupName);

//                    writer.WriteLine($"{relativeDest},{pg.ProductGroupId},{className},{split}");
//                }
//            }

//            CopyAndLog("train", trainFolder, trainCount);
//            CopyAndLog("val", valFolder, valCount);
//            CopyAndLog("test", testFolder, testCount);
//        }
//    }

//    private static string Slugify(string input)
//    {
//        if (string.IsNullOrWhiteSpace(input))
//            return "unknown";

//        input = input.Trim().ToLowerInvariant();

//        var chars = input
//            .Select(c => char.IsLetterOrDigit(c) ? c : ' ')
//            .ToArray();

//        var cleaned = new string(chars);
//        while (cleaned.Contains("  "))
//            cleaned = cleaned.Replace("  ", " ");

//        return cleaned.Replace(' ', '_');
//    }
//}
using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using WebGiayOnline.Data;
using WebGiayOnline.Models;   // chỉnh lại namespace nếu khác

public static class DatasetExporter
{
    // tỉ lệ chia train / val / test
    private const double TrainRatio = 0.8;
    private const double ValRatio = 0.1;  // phần còn lại là test

    public static void ExportDataset(
        ApplicationDbContext db,       // DbContext của bạn
        IWebHostEnvironment env,       // để lấy WebRootPath
        string datasetRootPath         // ví dụ: @"D:\MLDataset_Jordan"
    )
    {
        // Tạo thư mục root nếu chưa có
        if (!Directory.Exists(datasetRootPath))
        {
            Directory.CreateDirectory(datasetRootPath);
        }

        // Đường dẫn con
        string trainRoot = Path.Combine(datasetRootPath, "train");
        string valRoot = Path.Combine(datasetRootPath, "val");
        string testRoot = Path.Combine(datasetRootPath, "test");
        string csvPath = Path.Combine(datasetRootPath, "labels.csv");

        // 🔥 CLEAN: xoá dataset cũ nếu tồn tại
        if (Directory.Exists(trainRoot)) Directory.Delete(trainRoot, true);
        if (Directory.Exists(valRoot)) Directory.Delete(valRoot, true);
        if (Directory.Exists(testRoot)) Directory.Delete(testRoot, true);
        if (File.Exists(csvPath)) File.Delete(csvPath);

        // Tạo folder trống
        Directory.CreateDirectory(trainRoot);
        Directory.CreateDirectory(valRoot);
        Directory.CreateDirectory(testRoot);

        // Mở file labels.csv
        using var writer = new StreamWriter(csvPath);
        writer.WriteLine("image_path,product_group_id,class_name,split");

        string webRootPath = env.WebRootPath;   // wwwroot
        var rand = new Random();

        // 1) Lấy dữ liệu từ DB ra bộ nhớ trước
        var giayList = db.Giays
            .Include(g => g.ProductGroup)
            .Include(g => g.ProductImages)
            .AsNoTracking()
            .ToList();

        // 2) Group theo ProductGroupId trên C# (client-side)
        var groups = giayList
            .Where(g => g.ProductGroupId != null)
            .GroupBy(g => new
            {
                g.ProductGroupId,
                GroupName = g.ProductGroup != null ? g.ProductGroup.GroupName : "Unknown"
            })
            .Select(grp => new
            {
                ProductGroupId = grp.Key.ProductGroupId!.Value,
                grp.Key.GroupName,
                ImageUrls = grp
                    .Select(g => g.ImageUrl)                                  // ảnh chính
                    .Concat(grp.SelectMany(g => g.ProductImages               // ảnh phụ
                        .Select(pi => pi.ImageUrl)))
                    .Where(u => !string.IsNullOrWhiteSpace(u))
                    .Distinct()
                    .ToList()
            })
            .ToList();

        foreach (var pg in groups)
        {
            var imageUrls = pg.ImageUrls;  // List<string> đã distinct

            if (imageUrls.Count == 0)
                continue;

            // xáo trộn
            imageUrls = imageUrls.OrderBy(_ => rand.Next()).ToList();

            int total = imageUrls.Count;
            int trainCount = Math.Max(1, (int)Math.Round(total * TrainRatio));
            int valCount = (int)Math.Round(total * ValRatio);
            int testCount = total - trainCount - valCount;
            if (testCount < 0) testCount = 0;

            // tên folder: PG_{id}_{slug_name}
            string folderName = $"PG_{pg.ProductGroupId:D3}_{Slugify(pg.GroupName)}";

            string trainFolder = Path.Combine(trainRoot, folderName);
            string valFolder = Path.Combine(valRoot, folderName);
            string testFolder = Path.Combine(testRoot, folderName);

            Directory.CreateDirectory(trainFolder);
            Directory.CreateDirectory(valFolder);
            Directory.CreateDirectory(testFolder);

            int index = 0;

            void CopyAndLog(string split, string destFolder, int count)
            {
                for (int i = 0; i < count && index < total; i++, index++)
                {
                    string relativeUrl = imageUrls[index].TrimStart('/', '\\');
                    string sourcePath = Path.Combine(webRootPath, relativeUrl.Replace("/", "\\"));

                    if (!File.Exists(sourcePath))
                        continue; // bỏ qua nếu file không tồn tại

                    string fileName = Path.GetFileName(sourcePath);
                    string destPath = Path.Combine(destFolder, fileName);

                    // tránh trùng tên file
                    if (File.Exists(destPath))
                    {
                        string ext = Path.GetExtension(fileName);
                        string name = Path.GetFileNameWithoutExtension(fileName);
                        destPath = Path.Combine(destFolder, $"{name}_{Guid.NewGuid():N}{ext}");
                    }

                    File.Copy(sourcePath, destPath, overwrite: false);

                    // path tương đối tính từ datasetRootPath
                    string relativeDest = Path.GetRelativePath(datasetRootPath, destPath)
                        .Replace("\\", "/");

                    string className = Slugify(pg.GroupName);

                    writer.WriteLine($"{relativeDest},{pg.ProductGroupId},{className},{split}");
                }
            }

            // copy & log ảnh vào train/val/test
            CopyAndLog("train", trainFolder, trainCount);
            CopyAndLog("val", valFolder, valCount);
            CopyAndLog("test", testFolder, testCount);
        }
    }

    // đổi chuỗi thành kiểu slug: "Nike Downshifter 13" -> "nike_downshifter_13"
    private static string Slugify(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "unknown";

        input = input.Trim().ToLowerInvariant();

        var chars = input
            .Select(c => char.IsLetterOrDigit(c) ? c : ' ')
            .ToArray();

        var cleaned = new string(chars);
        while (cleaned.Contains("  "))
            cleaned = cleaned.Replace("  ", " ");

        return cleaned.Replace(' ', '_');
    }
}
