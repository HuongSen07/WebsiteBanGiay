using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class TripletCsvGenerator
{
    /// <summary>
    /// Tạo file triplets_{split}.csv từ thư mục datasetRoot/split
    /// split thường là "train" (cũng có thể là "val" nếu muốn).
    /// </summary>
    public static void GenerateTriplets(string datasetRoot, string split = "train")
    {
        string splitRoot = Path.Combine(datasetRoot, split);   // ví dụ: D:\MLDataset_Jordan\train
        if (!Directory.Exists(splitRoot))
            throw new DirectoryNotFoundException($"Không tìm thấy thư mục: {splitRoot}");

        var classFolders = Directory.GetDirectories(splitRoot);

        if (classFolders.Length < 2)
        {
            // TripletLoss cần ít nhất 2 class (2 ProductGroup khác nhau)
            Console.WriteLine("Cần ít nhất 2 ProductGroup (2 folder class) trong " + splitRoot);
            return;
        }

        var rand = new Random();
        var triplets = new List<string>();

        foreach (var classFolder in classFolders)
        {
            // lấy tất cả file ảnh trong 1 class
            var images = Directory.GetFiles(classFolder)
                .Where(IsImageFile)
                .ToArray();

            // cần ít nhất 2 ảnh để tạo A & P
            if (images.Length < 2)
                continue;

            // tạo triplet cho từng cặp liên tiếp (có thể điều chỉnh nếu muốn)
            for (int i = 0; i < images.Length - 1; i++)
            {
                string anchor = images[i];
                string positive = images[i + 1];

                // chọn 1 class khác làm Negative
                string negativeClassFolder;
                do
                {
                    negativeClassFolder = classFolders[rand.Next(classFolders.Length)];
                } while (negativeClassFolder == classFolder && classFolders.Length > 1);

                var negImages = Directory.GetFiles(negativeClassFolder)
                    .Where(IsImageFile)
                    .ToArray();

                if (negImages.Length == 0)
                    continue;

                string negative = negImages[rand.Next(negImages.Length)];

                // đưa về path tương đối so với datasetRoot (giống labels.csv)
                string anchorRel = Path.GetRelativePath(datasetRoot, anchor).Replace("\\", "/");
                string positiveRel = Path.GetRelativePath(datasetRoot, positive).Replace("\\", "/");
                string negativeRel = Path.GetRelativePath(datasetRoot, negative).Replace("\\", "/");

                triplets.Add($"{anchorRel},{positiveRel},{negativeRel}");
            }
        }

        string csvPath = Path.Combine(datasetRoot, $"triplets_{split}.csv");
        using (var writer = new StreamWriter(csvPath))
        {
            writer.WriteLine("anchor,positive,negative");
            foreach (var line in triplets)
            {
                writer.WriteLine(line);
            }
        }

        Console.WriteLine($"Đã tạo {csvPath} với {triplets.Count} triplet.");
    }

    // chỉ giữ lại file ảnh (jpg, png, jpeg…)
    private static bool IsImageFile(string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif";
    }
}
