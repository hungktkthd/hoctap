using System;
using System.IO;

namespace HaUIThesis
{
    public static partial class ThesisBuilder
    {
        static string Fig(string figsDir, string name) { return Path.Combine(figsDir, name); }

        static void BuildCoverAndFrontMatter(HaUIDocxBuilder b, string figsDir)
        {
            // ========== SECTION 1: SINGLE HaUI COVER PAGE (Logo + thinThickSmallGap border, unnumbered) ==========
            b.BuildSingleCoverPage(Fig(figsDir, "haui_logo.png"));

            // ========== SECTION 2: CONTINUOUS ARABIC PAGE NUMBERING STARTING AT PAGE 2 ==========
            b.AddFrontTitle("MỤC LỤC", false, true);
            b.InsertTocPlaceholder();

            b.AddFrontTitle("DANH MỤC HÌNH ẢNH", true, true);
            b.InsertLofPlaceholder();

            b.AddFrontTitle("DANH MỤC BẢNG BIỂU", true, true);
            b.InsertLotPlaceholder();
        }

        static void BuildIntroductionAndChapters1To2(HaUIDocxBuilder b, string figsDir)
        {
            // =========================================================================
            // MỞ ĐẦU (100% grounded in [1]-[4], zero external claims)
            // =========================================================================
            b.AddChapter("MỞ ĐẦU", true);

            b.AddPara("**Lý do chọn đề tài**", false, true, "left", 80);
            b.AddPara("Trong các dụng cụ, thiết bị sinh hoạt hằng ngày cũng như nhiều dây chuyền công nghiệp nhẹ và hệ thống tự động hóa công suất nhỏ, nhu cầu khai thác trực tiếp lưới điện xoay chiều một pha sẵn có đặt ra vai trò đặc biệt quan trọng cho động cơ không đồng bộ một pha [1, tr. 231, 319], [2]. Do có kết cấu đơn giản, làm việc chắc chắn, không dùng vành góp – chổi than và giá thành hạ, máy điện không đồng bộ nói chung và động cơ không đồng bộ một pha công suất từ vài oát đến vài trăm oát nói riêng là chủng loại động cơ được sử dụng hết sức rộng rãi [1, tr. 230, 319].");
            b.AddPara("Tuy nhiên, khác với động cơ không đồng bộ ba pha tạo sẵn từ trường quay tròn từ lưới ba pha đối xứng, việc đặt điện áp xoay chiều một pha lên một dây quấn duy nhất chỉ tạo ra từ trường đập mạch có trục từ đứng yên trong không gian, khiến mômen khởi động bằng không khi rôto đứng yên [1, tr. 320]. Để động cơ có thể tự mở máy và làm việc ổn định, cần phải phân tích sâu sắc bản chất điện từ theo thuyết hai từ trường quay, kết cấu dây quấn hai pha lệch nhau 90° điện kèm phần tử dịch pha, mô hình mạch điện thay thế hai nhánh thuận – ngược, quan hệ năng lượng và sự mở rộng sang động cơ chấp hành không đồng bộ hai pha trong điều khiển tự động [1]–[4].");
            b.AddPara("Bài tiểu luận “Nghiên cứu chi tiết động cơ không đồng bộ một pha” thuộc học phần *Máy điện trong thiết bị tự động và điều khiển* được thực hiện nhằm hệ thống hóa chặt chẽ, nhất quán và trung thực tuyệt đối theo bốn tài liệu giáo trình chuẩn [1]–[4] toàn bộ kiến thức về cấu tạo, nguyên lý từ trường quay, năm phương pháp mở máy, điều chỉnh tốc độ, mạch điện thay thế, cân bằng công suất, giải pháp vận hành động cơ ba pha trên lưới một pha và mở rộng sang động cơ chấp hành không đồng bộ hai pha.");

            b.AddPara("**Mục tiêu nghiên cứu**", false, true, "left", 80);
            b.AddPara("Đề tài tập trung giải quyết năm mục tiêu nghiên cứu cốt lõi sau đây:", false, false, "both", 60);
            b.AddBullet("Hệ thống hóa chi tiết cấu tạo phần tĩnh (vỏ máy, lõi thép kỹ thuật điện dày 0,5 mm, hệ thống dây quấn chính – phụ lệch 90° điện, sơ đồ trải dây quấn đồng tâm 24 rãnh), phần quay rôto lồng sóc, khe hở không khí, bộ phận phụ trợ mở máy và kết cấu cực lồi có vòng ngắn mạch.");
            b.AddBullet("Phân tích đầy đủ nguyên lý cảm ứng điện từ, thuyết hai từ trường quay, lý thuyết tổng hợp từ trường quay hai pha, chứng minh toán học vai trò điện dung dịch pha và cơ chế tạo từ trường quay ở động cơ vòng ngắn mạch.");
            b.AddBullet("Đánh giá ưu điểm, nhược điểm, đối chiếu năm phương pháp mở máy tiêu chuẩn cùng nguyên lý đảo chiều quay và các phương pháp điều chỉnh tốc độ động cơ không đồng bộ.");
            b.AddBullet("Xây dựng hệ phương trình điện từ, mạch điện thay thế hai nhánh thuận – ngược, phương pháp thành phần đối xứng hai pha, biểu thức mômen, ảnh hưởng điện trở rôto và quan hệ cân bằng công suất – hiệu suất.");
            b.AddBullet("Hệ thống hóa phạm vi ứng dụng thực tiễn của động cơ không đồng bộ một pha, giải pháp chuyển đổi động cơ không đồng bộ ba pha sang làm việc trên lưới một pha và mở rộng sang động cơ chấp hành không đồng bộ hai pha (điều khiển biên độ, pha, hỗn hợp và khắc phục hiện tượng tự quay).");

            b.AddPara("**Đối tượng và phạm vi nghiên cứu**", false, true, "left", 80);
            b.AddPara("Đối tượng nghiên cứu trọng tâm của bài tiểu luận là động cơ không đồng bộ một pha rôto lồng sóc công suất từ vài oát đến vài trăm oát với năm cấu hình mở máy cơ bản: điện trở mở máy, tụ điện mở máy, tụ điện làm việc, tụ điện mở máy – làm việc và vòng ngắn mạch [1, tr. 319–325], [2, tr. 20–23]. Phạm vi nghiên cứu mở rộng trực tiếp sang giải pháp đổi động cơ không đồng bộ ba pha công suất không quá 1,7 kW sang động cơ một pha kiểu điện dung [1, tr. 325–326] và động cơ chấp hành không đồng bộ hai pha công suất 0,1 ÷ 300 W làm việc theo nguyên lý từ trường hai pha – một pha trong hệ thống điều khiển tự động [3, tr. 49–50], [4, tr. 51–56].");
            b.AddPara("Toàn bộ 41 hình ảnh minh họa đơn lẻ kích thước lớn và 35 phương trình toán học trong tiểu luận đều được trích nguyên bản và gắn mã tham khảo trực tiếp tới bốn tài liệu giáo trình chuẩn [1]–[4]. Ngoài Mở đầu, Kết luận và Tài liệu tham khảo, nội dung chính gồm năm chương: Chương 1 trình bày tổng quan và cấu tạo; Chương 2 phân tích nguyên lý và lý thuyết từ trường quay; Chương 3 đánh giá mở máy và điều chỉnh tốc độ; Chương 4 xây dựng mô hình toán học và quan hệ năng lượng; Chương 5 trình bày ứng dụng thực tiễn, chuyển đổi động cơ ba pha sang một pha và mở rộng sang động cơ chấp hành không đồng bộ hai pha.");

            // =========================================================================
            // CHƯƠNG 1. TỔNG QUAN VÀ CẤU TẠO ĐỘNG CƠ KHÔNG ĐỒNG BỘ MỘT PHA
            // =========================================================================
            b.AddChapter("CHƯƠNG 1. TỔNG QUAN VÀ CẤU TẠO ĐỘNG CƠ KHÔNG ĐỒNG BỘ MỘT PHA");

            b.AddH2("1.1. Tổng quan về động cơ không đồng bộ một pha");
            b.AddH3("1.1.1. Khái niệm, dải công suất và đặc điểm năng lượng");
            b.AddPara("Động cơ không đồng bộ một pha là loại máy điện xoay chiều làm việc dựa trên hiện tượng cảm ứng điện từ, trong đó dây quấn Stato được nối trực tiếp vào lưới điện xoay chiều một pha, còn tốc độ quay ~n~ của rôto ở chế độ động cơ luôn nhỏ hơn tốc độ quay đồng bộ ~n~_{1} của từ trường quay trong khe hở không khí [1, tr. 238, 319]. Do không dùng cổ góp – chổi than và rôto thường là loại lồng sóc, động cơ có kết cấu đơn giản, làm việc chắc chắn và giá thành hạ [1, tr. 230, 319].");
            b.AddPara("Theo giáo trình [1, tr. 319], động cơ không đồng bộ một pha thường được chế tạo với công suất từ vài oát đến vài trăm oát để dùng trong các dụng cụ, thiết bị sinh hoạt và công nghiệp (ngoài ra còn có phương án đổi động cơ không đồng bộ ba pha công suất không quá 1,7 kW sang động cơ một pha kiểu điện dung [1, tr. 326]). Khi so sánh trên cùng một kích thước hình học với động cơ không đồng bộ ba pha, công suất của động cơ một pha theo lý thuyết chỉ bằng 70% công suất của động cơ ba pha; tuy nhiên, do các động cơ điện một pha có khả năng quá tải thấp nên trên thực tế, trừ loại động cơ điện kiểu điện dung ra, công suất của động cơ điện một pha chỉ đạt khoảng 40% đến 50% công suất của động cơ điện ba pha cùng kích thước [1, tr. 319].");

            b.AddH3("1.1.2. Vị trí và phân loại trong hệ thống máy điện điều khiển tự động");
            b.AddPara("Trong hệ thống phân loại máy điện dùng trong các thiết bị và hệ thống điều khiển tự động [2, tr. 2], [4, tr. 1–2], máy điện quay công suất nhỏ được chia theo chức năng thành hai nhóm lớn: nhóm máy điện động lực công suất nhỏ (tiêu biểu là động cơ không đồng bộ một pha và máy điện hai pha – một pha) và nhóm máy điện chấp hành – cung cấp tín hiệu (như động cơ chấp hành không đồng bộ hai pha, máy phát tốc, selsyn). Trong đó, theo nguyên lý làm việc, máy điện không đồng bộ thuộc nhóm máy điện xoay chiều cảm ứng giữ vai trò chủ lực ở cả phân hệ động lực lẫn phân hệ chấp hành [4, tr. 1–2].");
            b.AddPara("Nếu động cơ không đồng bộ một pha động lực ưu tiên kết cấu đơn giản, khe hở không khí nhỏ và điện trở rôto nhỏ để đạt hiệu suất và độ bền kinh tế, thì biến thể động cơ chấp hành không đồng bộ hai pha trong hệ điều khiển lại đặt trọng tâm vào các yêu cầu tính năng như đặc tính làm việc tuyến tính, tác động nhanh nhờ mômen quán tính rôto nhỏ, công suất điều khiển nhỏ và đặc biệt không được có hiện tượng tự quay khi mất tín hiệu điều khiển [3, tr. 49–50], [4, tr. 47, 54–56].");

            b.AddH2("1.2. Cấu tạo phần tĩnh (Stato)");
            b.AddPara("Tuy có nhiều kết cấu khác nhau tùy theo nguyên lý mở máy và yêu cầu tính năng, nhìn chung động cơ không đồng bộ một pha có kết cấu cơ bản tương tự động cơ không đồng bộ ba pha gồm phần tĩnh (Stato), phần quay (thường là rôto lồng sóc) cách nhau bởi khe hở không khí đều ~δ~, chỉ khác ở chỗ trên Stato thường bố trí hai dây quấn là dây quấn chính (dây quấn làm việc) và dây quấn phụ (dây quấn mở máy) [1, tr. 319]. Hình 1.1 trình bày cấu tạo tổng thể của động cơ một pha trích nguyên bản từ tài liệu [2, tr. 12] và Hình 1.2 trình bày mặt cắt kết cấu động cơ không đồng bộ rôto lồng sóc theo Hình 15-4 [1, tr. 228].");
            b.AddFigure("Hình 1.1:", "Cấu tạo tổng thể động cơ không đồng bộ một pha (trích nguyên bản [2, tr. 12]).", Fig(figsDir, "fig1_01_overview_dktd.png"), 14.8, 10.0);
            b.AddFigure("Hình 1.2:", "Mặt cắt kết cấu động cơ không đồng bộ rôto lồng sóc (trích nguyên bản Hình 15-4 [1, tr. 228]).", Fig(figsDir, "fig1_02_cutaway_mdt1.png"), 15.2, 9.5);

            b.AddH3("1.2.1. Vỏ máy, nắp máy và lõi thép kỹ thuật điện");
            b.AddPara("Vỏ máy có tác dụng cố định lõi sắt và dây quấn Stato, không dùng để làm mạch dẫn từ [1, tr. 226]. Theo giáo trình [1, tr. 226], vỏ máy thường được đúc bằng gang; đối với các máy có công suất tương đối lớn (cỡ 1000 kW) thường dùng thép tấm hàn lại làm thành vỏ. Hai đầu vỏ máy lắp hai nắp máy có đặt ổ trục đỡ rôto nhằm bảo đảm khe hở không khí đồng đều theo chu vi.");
            b.AddPara("Lõi sắt Stato là phần dẫn từ của máy, làm việc dưới tác dụng của từ trường xoay chiều. Để giảm tổn hao do dòng điện xoáy (dòng Foucault) và từ trễ trong lõi thép, lõi sắt được ghép từ những lá thép kỹ thuật điện dày 0,5 mm có phủ sơn cách điện trên bề mặt rồi ép chặt lại [1, tr. 226]. Mặt trong lõi sắt Stato có dập các rãnh để đặt dây quấn. Theo [1, tr. 226–227], khi đường kính ngoài lõi sắt nhỏ hơn 990 mm (đặc trưng cho máy điện công suất nhỏ như động cơ một pha) thì dùng cả tấm tròn nguyên ép lại, còn khi đường kính ngoài lớn hơn 990 mm thì ghép từ những tấm hình rẻ quạt như minh họa nguyên bản trên Hình 1.3 (Hình 15-1 [1, tr. 227]). Ảnh chụp thực tế cụm lõi thép và dây quấn Stato động cơ một pha trích từ [2, tr. 12] được thể hiện trên Hình 1.4.");
            b.AddFigure("Hình 1.3:", "Lá thép kỹ thuật điện hình rẻ quạt ghép lõi sắt Stato máy điện không đồng bộ cỡ vừa và lớn (trích nguyên bản Hình 15-1 [1, tr. 227]).", Fig(figsDir, "fig1_03_stator_lam.png"), 15.2, 7.8);
            b.AddFigure("Hình 1.4:", "Ảnh thực tế cụm Stato và dây quấn động cơ một pha (trích nguyên bản [2, tr. 12]).", Fig(figsDir, "fig1_04_stator_real.png"), 13.2, 9.5);

            b.AddH3("1.2.2. Hệ thống dây quấn Stato hai pha và sơ đồ trải đồng tâm");
            b.AddPara("Xét về bản chất điện từ của hệ thống dây quấn, động cơ không đồng bộ một pha hai dây quấn thực chất là máy điện hai pha [2, tr. 13]. Trên lõi thép Stato đặt hai bộ dây quấn độc lập có trục từ lệch nhau một góc điện bằng 90° trong không gian: dây quấn chính (dây quấn làm việc ~W~_{~A~}) nối với lưới điện trong suốt quá trình làm việc và dây quấn phụ (dây quấn mở máy ~W~_{~B~}) nối nối tiếp với phần tử phụ trợ mở máy [1, tr. 319], [2, tr. 13, 20]. Bố trí hình học hai dây quấn lệch 90° điện [2, tr. 13] và phân bố sức từ động của dây quấn phân bố trong khe hở không khí [2, tr. 16] được trình bày nguyên bản trên Hình 1.5 và Hình 1.6.");
            b.AddFigure("Hình 1.5:", "Bố trí hai dây quấn chính – phụ lệch nhau 90° điện trên Stato (trích nguyên bản [2, tr. 13]).", Fig(figsDir, "fig1_05_two_windings.png"), 14.2, 9.2);
            b.AddFigure("Hình 1.6:", "Phân bố sức từ động của dây quấn Stato trong khe hở không khí (trích nguyên bản [2, tr. 16]).", Fig(figsDir, "fig1_06_mmf_dist.png"), 15.2, 8.0);

            b.AddPara("Trong kết cấu dây quấn đồng tâm một lớp điển hình trình bày tại tài liệu [2, tr. 17] đối với lõi thép Stato có ~N~_{~s~} = 24 rãnh và số cực từ 2~p~ = 2 (~p~ = 1 đôi cực), góc lệch điện giữa hai rãnh kề nhau là ~α~_{~es~} = 2~πp~/~N~_{~s~} = 2~π~/24 (tức 15° điện). Trên sơ đồ trải nguyên bản Hình 1.7 [2, tr. 17], dây quấn chính (ký hiệu M – M′) chiếm 16 trên 24 rãnh (bằng 2/3 tổng số rãnh Stato) và dây quấn phụ (ký hiệu Aux – Aux′) chiếm 8 trên 24 rãnh còn lại (bằng 1/3 tổng số rãnh), với hai trục cực từ đặt lệch nhau đúng 90° điện (tương ứng 6 bước rãnh). Các bối dây lồng đồng tâm giúp phân bố sức từ động gần dạng hình sin nhằm hạn chế các sóng điều hòa không gian bậc cao [1, tr. 251], [2, tr. 16–17].");
            b.AddFigure("Hình 1.7:", "Sơ đồ trải dây quấn đồng tâm Stato 24 rãnh với 2~p~ = 2 (trích nguyên bản [2, tr. 17]).", Fig(figsDir, "fig1_07_24slot_winding.png"), 15.2, 10.2);

            b.AddH2("1.3. Cấu tạo phần quay (Rôto lồng sóc) và khe hở không khí");
            b.AddH3("1.3.1. Kết cấu rôto lồng sóc và tác dụng của rãnh chéo");
            b.AddPara("Trong động cơ không đồng bộ một pha, phần quay hầu hết sử dụng rôto lồng sóc [1, tr. 319]. Lõi sắt rôto gồm các lá thép kỹ thuật điện ghép lại và ép trực tiếp lên trục máy; mặt ngoài lõi sắt dập rãnh để đặt dây quấn rôto [1, tr. 227]. Dây quấn rôto kiểu lồng sóc gồm các thanh dẫn đặt trong rãnh và được nối ngắn mạch ở hai đầu bởi hai vòng ngắn mạch; trong các động cơ công suất nhỏ, dây quấn lồng sóc thường được đúc nguyên khối bằng nhôm kèm cánh quạt làm mát ở hai mặt đầu, hoặc chế tạo bằng thanh đồng hàn với vòng ngắn mạch [1, tr. 227].");
            b.AddPara("Do sức điện động cảm ứng trong thanh dẫn rôto rất nhỏ nên không cần bọc cách điện giữa thanh dẫn lồng sóc với lõi sắt rôto [1, tr. 227]. Để cải thiện tính năng mở máy ở máy công suất tương đối lớn, rãnh rôto có thể chế tạo dạng rãnh sâu hoặc hai lồng sóc (lồng sóc kép); còn trong các động cơ rôto lồng sóc công suất nhỏ, rãnh rôto thường được làm chéo đi một góc so với tâm trục (thường chéo một bước răng) để làm yếu sóng điều hòa răng, trừ khử mômen phụ, giảm rung động và tạp âm điện từ [1, tr. 228, 253–254]. Kết cấu dây quấn lồng sóc bằng đồng (Hình 15-2 [1, tr. 227]), các kiểu rãnh đặc biệt của rôto lồng sóc (Hình 15-3 [1, tr. 228]) và ảnh chụp thực tế cụm rôto lồng sóc đúc nhôm [2, tr. 13] được thể hiện nguyên bản lần lượt trên Hình 1.8, Hình 1.9 và Hình 1.10.");
            b.AddFigure("Hình 1.8:", "Dây quấn rôto kiểu lồng sóc làm bằng đồng (trích nguyên bản Hình 15-2 [1, tr. 227]).", Fig(figsDir, "fig1_08_cage_winding.png"), 11.5, 10.5);
            b.AddFigure("Hình 1.9:", "Những kiểu rãnh đặc biệt của rôto lồng sóc: 1) rãnh sâu; 2) rãnh hai lồng sóc thanh dẫn đồng (a) và đúc nhôm (b) (trích nguyên bản Hình 15-3 [1, tr. 228]).", Fig(figsDir, "fig1_09_rotor_slots.png"), 14.6, 11.5);
            b.AddFigure("Hình 1.10:", "Ảnh thực tế cụm rôto lồng sóc đúc nhôm (trích nguyên bản [2, tr. 13]).", Fig(figsDir, "fig1_10_rotor_real.png"), 13.6, 9.6);

            b.AddH3("1.3.2. Vai trò điện từ của khe hở không khí");
            b.AddPara("Vì rôto của máy điện không đồng bộ là một khối trụ tròn nên khe hở không khí ~δ~ giữa mặt trong lõi sắt Stato và mặt ngoài lõi sắt Rôto đều dọc theo chu vi [1, tr. 228]. Theo giáo trình [1, tr. 228, 230], khe hở không khí trong máy điện không đồng bộ cỡ nhỏ và vừa được chế tạo rất nhỏ, nằm trong khoảng 0,2 đến 1 mm, nhằm hạn chế dòng điện từ hóa lấy từ lưới điện vào và qua đó nâng cao hệ số công suất cos~φ~ của máy.");
            b.AddPara("Tuy nhiên, chiều dày khe hở không khí cũng không thể thu nhỏ tùy ý mà phải bảo đảm độ chính xác lắp ráp cơ khí và độ đồng tâm trục. Nếu khe hở không khí không đều dọc theo chu vi sẽ xuất hiện lực từ kéo lệch một chiều theo hướng kính gây chấn động, rung ồn khi rôto quay hoặc thậm chí gây cọ xát cơ khí giữa rôto và stato [1, tr. 253], [4, tr. 56].");

            b.AddH2("1.4. Bộ phận phụ trợ mở máy và kết cấu Stato cực lồi vòng ngắn mạch");
            b.AddH3("1.4.1. Điện trở mở máy, tụ điện mở máy – làm việc và bộ ngắt ly tâm");
            b.AddPara("Nhằm tạo ra góc lệch pha thời gian giữa dòng điện hai dây quấn Stato để sinh mômen khởi động ban đầu, nhánh dây quấn phụ ~W~_{~B~} được mắc nối tiếp thêm điện trở mở máy (~R~_{k}) hoặc điện dung (tụ điện mở máy ~C~_{k}, tụ điện làm việc ~C~_{lv}) theo các sơ đồ nguyên bản trình bày tại Hình 3.1 [1, tr. 319, 324].");
            b.AddSubItemHeading("a) Tụ điện mở máy C_{k} và tụ điện làm việc C_{lv}");
            b.AddPara("Trong động cơ một pha mở máy bằng điện dung, tụ điện mở máy ~C~_{k} có trị số điện dung lớn được nối nối tiếp với dây quấn phụ trong giai đoạn khởi động để đưa góc lệch pha giữa dòng điện dây quấn chính và dây quấn phụ lên gần 90°, tạo mômen mở máy lớn rồi được ngắt ra khi động cơ đã tăng tốc [1, tr. 324]. Trong khi đó, tụ điện làm việc ~C~_{lv} được đấu nối tiếp thường trực với dây quấn phụ trong suốt quá trình vận hành (ở động cơ tụ làm việc hoặc kết hợp song song với nhánh ~C~_{k} ở động cơ tụ kép), giúp duy trì từ trường quay gần tròn ở chế độ làm việc định mức, qua đó cải thiện rõ rệt hiệu suất và hệ số công suất cos~φ~ [1, tr. 319, 324].");
            b.AddSubItemHeading("b) Điện trở mở máy R_{k} và bộ ngắt điện kiểu ly tâm");
            b.AddPara("Ở phương pháp mở máy bằng điện trở, có thể mắc thêm điện trở phụ ~R~_{k} vào nhánh dây quấn phụ hoặc thực tế chỉ cần thiết kế sao cho bản thân dây quấn phụ có điện trở tương đối lớn để đơn giản hóa kết cấu [1, tr. 324]. Đối với các loại động cơ mà dây quấn phụ chỉ tham gia lúc mở máy (pha điện trở, tụ mở máy và nhánh tụ ~C~_{k} của tụ kép), trong mạch phụ phải lắp bộ ngắt điện kiểu ly tâm (công tắc ly tâm — CTLT): khi tốc độ rôto trong quá trình mở máy đạt đến 75 ÷ 80% tốc độ đồng bộ ~n~_{1} (trên đồ thị đặc tính [2, tr. 21–22] ghi điểm ngắt tại 80% tốc độ đồng bộ), bộ ngắt ly tâm tự động cắt dây quấn phụ hoặc tụ khởi động ra khỏi lưới điện [1, tr. 319, 324].");

            b.AddH3("1.4.2. Kết cấu Stato cực lồi có vòng ngắn mạch và bảng tổng hợp cấu tạo");
            b.AddPara("Đối với động cơ công suất rất nhỏ có yêu cầu kết cấu đơn giản, không cần dây quấn phụ và không cần bộ ngắt ly tâm, người ta chế tạo động cơ không đồng bộ một pha có vòng ngắn mạch như trình bày nguyên bản trên Hình 1.11 (Hình 21-7 [1, tr. 325]). Trong kết cấu này, Stato có dạng cực từ lồi mang cuộn dây chính; trên mỗi đầu cực từ đặt một vòng ngắn mạch ~F~ đóng vai trò dây quấn phụ, ôm lấy khoảng 1/3 bề mặt cực từ [1, tr. 325].");
            b.AddFigure("Hình 1.11:", "Sơ đồ động cơ điện không đồng bộ một pha có vòng ngắn mạch (trích nguyên bản Hình 21-7 [1, tr. 325]).", Fig(figsDir, "fig1_11_shaded_pole.png"), 10.6, 12.8);

            b.AddPara("Toàn bộ các bộ phận cấu thành, kết cấu chế tạo, thông số chuẩn trích từ giáo trình và vai trò kỹ thuật của động cơ không đồng bộ một pha được tổng hợp hệ thống trong Bảng 1.1.");
            b.AddTable("Bảng 1.1:", "Tổng hợp cấu tạo và thông số kỹ thuật chuẩn của động cơ IM 1 pha",
                new[] { "Bộ phận chính", "Vật liệu và kết cấu chế tạo", "Thông số chuẩn giáo trình", "Chức năng kỹ thuật chính" },
                new[] {
                    new[] { "Vỏ máy và nắp máy", "Thường đúc bằng gang (máy rất lớn cỡ 1000 kW dùng thép tấm hàn); hai đầu có nắp đỡ ổ trục.", "Không dùng làm mạch dẫn từ [1, tr. 226].", "Cố định lõi sắt và dây quấn Stato, giữ đồng tâm trục rôto." },
                    new[] { "Lõi sắt Stato", "Ghép từ các lá thép kỹ thuật điện phủ sơn cách điện ép chặt; mặt trong dập rãnh đặt dây quấn.", "Chiều dày lá thép 0,5 mm; ~D~_{ngoài} < 990 mm dùng tấm tròn nguyên [1, tr. 226].", "Dẫn từ thông chính xoay chiều và hạn chế tổn hao dòng xoáy Foucault." },
                    new[] { "Dây quấn Stato", "Hai dây quấn: chính ~W~_{~A~} (làm việc) và phụ ~W~_{~B~} (mở máy), thường quấn đồng tâm một lớp.", "Đặt lệch 90° điện; sơ đồ 24 rãnh: ~W~_{~A~} chiếm 16/24 (2/3), ~W~_{~B~} chiếm 8/24 (1/3) [2, tr. 17].", "Tạo sức từ động tổng hợp hình thành từ trường quay trong khe hở." },
                    new[] { "Rôto lồng sóc", "Lõi thép ghép lá ép lên trục; thanh dẫn nhôm đúc hoặc đồng nối hai vòng ngắn mạch.", "Thanh dẫn không cần cách điện; máy nhỏ làm rãnh chéo một bước răng [1, tr. 227–228, 254].", "Cảm ứng dòng điện sinh mômen quay; rãnh chéo trừ khử mômen phụ." },
                    new[] { "Khe hở không khí ~δ~", "Khe hở đều dọc chu vi giữa lõi sắt Stato và mặt trụ tròn Rôto.", "~δ~ = 0,2 ÷ 1 mm (máy cỡ nhỏ và vừa) [1, tr. 228].", "Cho phép rôto quay tự do; giữ nhỏ để giảm dòng từ hóa, tăng cos~φ~ [1, tr. 230]." },
                    new[] { "Phụ trợ mở máy / Vòng ~F~", "Điện trở ~R~_{k}, tụ mở máy ~C~_{k}, tụ làm việc ~C~_{lv}, bộ ngắt ly tâm; hoặc cực lồi mang vòng ngắn mạch ~F~.", "Bộ ngắt ly tâm cắt ở 75 ÷ 80% ~n~_{1} [1, tr. 319]; vòng ~F~ ôm ≈ 1/3 cực từ [1, tr. 325].", "Tạo lệch pha thời gian giữa hai nhánh từ thông sinh mômen mở máy." }
                },
                new[] { 1550, 2500, 2350, 2387 }, "Nguồn: Tổng hợp trực tiếp từ [1, tr. 226–230, 254, 319, 324–325] và [2, tr. 12–17, 20–22].", true, 11.5);

            // =========================================================================
            // CHƯƠNG 2. NGUYÊN LÝ HOẠT ĐỘNG VÀ LÝ THUYẾT TỪ TRƯỜNG QUAY
            // =========================================================================
            b.AddChapter("CHƯƠNG 2. NGUYÊN LÝ HOẠT ĐỘNG VÀ LÝ THUYẾT TỪ TRƯỜNG QUAY");

            b.AddH2("2.1. Nguyên lý cảm ứng điện từ và cơ chế tạo mômen quay");
            b.AddH3("2.1.1. Tốc độ đồng bộ, hệ số trượt và tần số dòng điện rôto");
            b.AddPara("Khi dây quấn Stato được cấp dòng xoay chiều tần số ~f~_{1} và tạo ra trong khe hở không khí một từ trường quay có số đôi cực ~p~, tốc độ quay đồng bộ ~n~_{1} (vòng/phút) và tốc độ góc đồng bộ ~ω~_{1} (rad/s) của từ trường quay được xác định theo [1, tr. 233, 246–247]:");
            b.AddEquation(M.Cat(M.VarSub("n", "1"), M.Op("="), M.Frac(M.Cat(M.Txt("60"), M.VarSub("f", "1")), M.Var("p")), M.Txt("  ;    "), M.VarSub("ω", "1"), M.Op("="), M.Frac(M.Cat(M.Txt("2π"), M.VarSub("n", "1")), M.Txt("60")), M.Op("="), M.Frac(M.Cat(M.Txt("2π"), M.VarSub("f", "1")), M.Var("p"))), "(2.1) [1]", true);
            b.AddPara("Trong biểu thức (2.1), ~f~_{1} là tần số dòng điện lưới (Hz) và ~p~ là số đôi cực từ của dây quấn Stato. Với lưới điện tần số tiêu chuẩn ~f~_{1} = 50 Hz, các tốc độ đồng bộ ứng với ~p~ = 1, 2 và 3 lần lượt bằng 3000, 1500 và 1000 vòng/phút.", false);
            b.AddPara("Để có chuyển động tương đối giữa từ trường quay và dây quấn rôto, ở chế độ động cơ tốc độ quay ~n~ của rôto luôn nhỏ hơn tốc độ đồng bộ ~n~_{1}. Độ sai khác tốc độ được đặc trưng bằng hệ số trượt ~s~ và quyết định tần số dòng điện cảm ứng ~f~_{2} trong mạch rôto theo [1, tr. 238, CT (16-15)]:");
            b.AddEquation(M.Cat(M.Var("s"), M.Op("="), M.Frac(M.Cat(M.VarSub("n", "1"), M.Op("−"), M.Var("n")), M.VarSub("n", "1")), M.Txt("  ;    "), M.VarSub("f", "2"), M.Op("="), M.Var("s"), M.VarSub("f", "1")), "(2.2) [1]", true);
            b.AddPara("Khi rôto đứng yên (~n~ = 0), hệ số trượt bằng ~s~ = 1 nên ~f~_{2} = ~f~_{1}. Khi động cơ làm việc ở tải định mức, hệ số trượt nằm trong khoảng ~s~ = 0,02 ÷ 0,05 (hoặc khoảng 1,5 ÷ 5% theo [1, tr. 238, 254]), tương ứng với tốc độ định mức ~n~_{đm} = ~n~_{1}(1 − ~s~_{đm}) ≈ 95% ÷ 98% ~n~_{1}. Bảng 2.1 trình bày các trị số tốc độ đồng bộ, tốc độ định mức và tần số dòng rôto tính trực tiếp từ (2.1), (2.2) và (2.6) ở tần số ~f~_{1} = 50 Hz.", false);
            b.AddTable("Bảng 2.1:", "Thông số tốc độ đồng bộ, tốc độ định mức và tần số dòng rôto với ~f~_{1} = 50 Hz",
                new[] { "Số cực (2~p~)", "Tốc độ đồng bộ ~n~_{1} (vòng/phút)", "Tốc độ góc ~ω~_{1} (rad/s)", "Tốc độ định mức ~n~_{đm} (~s~ = 0,02 ÷ 0,05)", "Tần số rôto thuận ~f~_{2~A~} / ngược ~f~_{2~B~}" },
                new[] {
                    new[] { "2 cực (~p~ = 1)", "3000", "314,16", "2850 ÷ 2940 vòng/phút", "~f~_{2~A~} = 1,0 ÷ 2,5 Hz ; ~f~_{2~B~} = 97,5 ÷ 99,0 Hz" },
                    new[] { "4 cực (~p~ = 2)", "1500", "157,08", "1425 ÷ 1470 vòng/phút", "~f~_{2~A~} = 1,0 ÷ 2,5 Hz ; ~f~_{2~B~} = 97,5 ÷ 99,0 Hz" },
                    new[] { "6 cực (~p~ = 3)", "1000", "104,72", "950 ÷ 980 vòng/phút", "~f~_{2~A~} = 1,0 ÷ 2,5 Hz ; ~f~_{2~B~} = 97,5 ÷ 99,0 Hz" }
                },
                new[] { 1450, 1550, 1450, 1950, 2387 }, "Nguồn: Tính trực tiếp từ các công thức (2.1), (2.2), (2.6) với ~s~ = 0,02 ÷ 0,05 theo [1, tr. 238, 320].", true, 11.0);

            b.AddH3("2.1.2. Cơ chế cảm ứng điện từ kiểu máy biến áp và lực điện từ quay rôto");
            b.AddPara("Theo cách tiếp cận trong giáo trình [1, tr. 232], máy điện không đồng bộ có hai mạch điện Stato và Rôto không nối trực tiếp về điện mà chỉ liên hệ với nhau bằng cảm ứng điện từ, nên có thể xem máy điện không đồng bộ như một máy biến áp có dây quấn Stato là dây quấn sơ cấp, dây quấn Rôto là dây quấn thứ cấp và sự liên hệ giữa hai mạch được thực hiện thông qua từ trường quay trong khe hở không khí.");
            b.AddPara("Khi từ trường quay cắt các thanh dẫn của dây quấn rôto lồng sóc đang ngắn mạch, trong các thanh dẫn cảm ứng nên sức điện động và sinh ra dòng điện cảm ứng chạy khép kín trong mạch rôto [1, tr. 237–238]. Sự tác dụng tương hỗ giữa từ trường quay và dòng điện rôto sinh ra lực điện từ và mômen điện từ kéo rôto quay cùng chiều với từ trường quay. Ở chế độ động cơ điện, rôto luôn quay với tốc độ 0 < ~n~ < ~n~_{1}, bởi nếu rôto quay bằng tốc độ đồng bộ (~n~ = ~n~_{1}, ~s~ = 0) thì tốc độ cắt tương đối giữa từ trường và thanh dẫn bằng không, làm sức điện động cảm ứng, dòng điện rôto và mômen quay đều triệt tiêu [1, tr. 238].");

            b.AddH2("2.2. Thuyết hai từ trường quay và bản chất không tự mở máy");
            b.AddH3("2.2.1. Phân tích sức từ động đập mạch thành hai sóng quay ngược chiều");
            b.AddPara("Xét động cơ không đồng bộ một pha khi chỉ nối một dây quấn chính vào lưới điện xoay chiều một pha. Sóng cơ bản của sức từ động (STĐ) sinh ra bởi một pha dây quấn đứng yên là một sóng từ trường đập mạch có vị trí trục cố định trong không gian và biên độ biến thiên hình sin theo thời gian. Theo biến đổi lượng giác trong giáo trình [1, tr. 169, CT (11-4a)], STĐ đập mạch được phân tích tương đương thành tổng của hai sóng STĐ quay tròn có biên độ đều bằng một nửa biên độ cực đại ~F~_{~m~}, quay với cùng tốc độ đồng bộ ~n~_{1} nhưng ngược chiều nhau:");
            b.AddEquation(M.Cat(M.VarSub("F", "m"), M.Txt("sin"), M.Var("ωt"), M.Txt("cos"), M.Var("α"), M.Op("="), M.Frac(M.Txt("1"), M.Txt("2")), M.VarSub("F", "m"), M.Txt("sin"), M.Paren(M.Cat(M.Var("ωt"), M.Op("−"), M.Var("α"))), M.Op("+"), M.Frac(M.Txt("1"), M.Txt("2")), M.VarSub("F", "m"), M.Txt("sin"), M.Paren(M.Cat(M.Var("ωt"), M.Op("+"), M.Var("α"))), M.Op("="), M.VarSub("F", "1"), M.Op("+"), M.VarSub("F", "2")), "(2.3) [1]", true);
            b.AddPara("Trong công thức (2.3), ~F~_{1} (tương ứng từ thông quay thuận ~Φ~_{~A~}) quay theo chiều dương tốc độ +~n~_{1}, còn ~F~_{2} (tương ứng từ thông quay ngược ~Φ~_{~B~}) quay theo chiều ngược lại tốc độ −~n~_{1}. Do đó, có thể xem động cơ không đồng bộ một pha tương đương như một động cơ ba pha có dây quấn Stato gồm hai phần giống nhau mắc nối tiếp sinh ra hai từ trường quay ngược chiều nhau ~Φ~_{~A~} và ~Φ~_{~B~} [1, tr. 320]. Hình 2.1 (Hình 11-3 [1, tr. 169]) minh họa phân tích STĐ đập mạch và Hình 2.2 (Hình 21-1 [1, tr. 320]) trình bày sơ đồ nguyên lý làm việc tương đương này.", false);
            b.AddFigure("Hình 2.1:", "Phân tích sức từ động đập mạch thành hai sức từ động quay ngược chiều (trích nguyên bản Hình 11-3 [1, tr. 169]).", Fig(figsDir, "fig2_01_ferraris_mmf.png"), 15.0, 9.8);
            b.AddFigure("Hình 2.2:", "Nguyên lý làm việc của động cơ điện không đồng bộ một pha (trích nguyên bản Hình 21-1 [1, tr. 320]).", Fig(figsDir, "fig2_02_im1ph_principle.png"), 15.3, 8.8);
            b.AddPara("Từ biểu thức tổng quát của biên độ STĐ sóng điều hòa bậc ~ν~ trong một pha dây quấn xoay chiều [1, tr. 179, CT (11-32)], với sóng cơ bản (~ν~ = 1) biên độ STĐ pha được tính bằng:");
            b.AddEquation(M.Cat(M.VarSub("F", "f"), M.Op("="), M.Frac(M.Cat(M.Txt("2"), M.Sqrt(M.Txt("2"))), M.Txt("π")), M.Frac(M.Cat(M.Var("w"), M.VarSub("k", "dq1", true)), M.Var("p")), M.Var("I"), M.Op("="), M.Txt("0,9"), M.Frac(M.Cat(M.Var("w"), M.VarSub("k", "dq1", true)), M.Var("p")), M.Var("I")), "(2.4) [1]", true);
            b.AddPara("trong đó ~w~ là số vòng dây nối tiếp của pha, ~k~_{dq1} là hệ số dây quấn sóng cơ bản và ~I~ là trị số hiệu dụng của dòng điện pha [1, tr. 179].", false);

            b.AddH3("2.2.2. Phân tích mômen thuận, mômen ngược và trạng thái đứng yên");
            b.AddPara("Khi rôto quay theo chiều của từ trường thuận ~Φ~_{~A~} với tốc độ ~n~ (hệ số trượt thuận ~s~ = (~n~_{1} − ~n~)/~n~_{1}), xét chuyển động tương đối với từ trường ngược ~Φ~_{~B~} quay ở tốc độ −~n~_{1}, hệ số trượt của rôto đối với từ trường ngược là [1, tr. 320]:");
            b.AddEquation(M.Cat(M.VarSub("s", "B"), M.Op("="), M.Frac(M.Cat(M.Op("−"), M.VarSub("n", "1"), M.Op("−"), M.Var("n")), M.Cat(M.Op("−"), M.VarSub("n", "1"))), M.Op("="), M.Frac(M.Cat(M.VarSub("n", "1"), M.Op("+"), M.Var("n")), M.VarSub("n", "1")), M.Op("="), M.Txt("2"), M.Op("−"), M.Var("s")), "(2.5) [1]", true);
            b.AddPara("Tương ứng, hai từ trường quay thuận và ngược cảm ứng trong mạch rôto hai dòng điện có tần số xác định bởi [1, tr. 320, CT (21-1), (21-2)]:", false);
            b.AddEquation(M.Cat(M.VarSub("f", "2A"), M.Op("="), M.Var("s"), M.VarSub("f", "1"), M.Txt("  ;    "), M.VarSub("f", "2B"), M.Op("="), M.Paren(M.Cat(M.Txt("2"), M.Op("−"), M.Var("s"))), M.VarSub("f", "1")), "(2.6) [1]", true);
            b.AddPara("Khi bỏ qua sự bão hòa của mạch từ và áp dụng nguyên lý xếp chồng, trong khoảng 0 < ~s~ < 1 đối với từ trường thuận ~Φ~_{~A~} máy làm việc ở chế độ động cơ sinh mômen thuận ~M~_{~A~} > 0, còn đối với từ trường ngược ~Φ~_{~B~} do hệ số trượt bằng 2 − ~s~ > 1 nên máy làm việc ở chế độ hãm sinh mômen hãm ngược −~M~_{~B~} < 0; ngược lại khi 1 < ~s~ < 2 thì 0 < 2 − ~s~ < 1 nên ~Φ~_{~B~} làm việc ở chế độ động cơ còn ~Φ~_{~A~} ở chế độ hãm [1, tr. 320]. Mômen tổng hợp ~M~ = ~M~_{~A~} + (−~M~_{~B~}) được thể hiện nguyên bản theo Hình 21-2 [1, tr. 320] trên Hình 2.3. Khi rôto đứng yên (~n~ = 0, ~s~ = 1), hệ số trượt đối với hai từ trường đều bằng 1 nên ~M~_{~A~} và ~M~_{~B~} bằng nhau và ngược chiều, làm mômen mở máy tổng bằng không (~M~ = 0) nên động cơ một pha không thể tự mở máy được. Tuy nhiên, nếu dùng ngoại lực đẩy rôto quay theo một chiều bất kỳ (~s~ < 1) thì mômen tổng khác không (~M~ > 0) và động cơ sẽ tự tiếp tục quay theo chiều đó [1, tr. 320].");
            b.AddFigure("Hình 2.3:", "Đặc tính mômen ~M~ = ~f~(~s~) của động cơ không đồng bộ một pha (trích nguyên bản Hình 21-2 [1, tr. 320]).", Fig(figsDir, "fig2_03_torque_split.png"), 14.4, 10.0);

            b.AddH2("2.3. Từ trường quay hai pha, điều kiện quay tròn và tham số pha phụ");
            b.AddH3("2.3.1. Từ trường quay elip và điều kiện tạo từ trường quay tròn hai pha");
            b.AddPara("Để tạo ra mômen mở máy khác không ngay tại ~n~ = 0, trên Stato đặt thêm dây quấn phụ ~W~_{~B~} lệch pha không gian một góc ~θ~ so với dây quấn chính ~W~_{~A~} và tạo ra góc lệch pha thời gian ~β~ giữa hai dòng điện pha [1, tr. 170–171], [2, tr. 17–18]. Trong trường hợp hai thành phần từ trường có biên độ khác nhau hoặc góc lệch pha khác ~π~/2, quỹ tích đầu mút véctơ sức từ động tổng là một hình elip (từ trường quay elip), như trình bày nguyên bản theo Hình 11-4 [1, tr. 170] trên Hình 2.4 và Hình 11-5 [1, tr. 171] trên Hình 2.5. Sơ đồ hai cuộn dây chính – khởi động cùng phân tích từ trường quay thuận – ngược (−~ωt~, +~ωt~) theo tài liệu [2, tr. 17] được thể hiện trên Hình 2.6.");
            b.AddFigure("Hình 2.4:", "Từ trường quay hình elip khi hai pha có biên độ sức từ động khác nhau (trích nguyên bản Hình 11-4 [1, tr. 170]).", Fig(figsDir, "fig2_04_elliptic_amp.png"), 11.2, 12.2);
            b.AddFigure("Hình 2.5:", "Từ trường quay hình elip khi góc lệch pha thời gian ~β~ ≠ ~π~/2 (trích nguyên bản Hình 11-5 [1, tr. 171]).", Fig(figsDir, "fig2_05_elliptic_phase.png"), 10.6, 12.6);
            b.AddFigure("Hình 2.6:", "Hai dây quấn chính – khởi động và phân tích thành phần từ trường quay thuận – ngược (trích nguyên bản [2, tr. 17]).", Fig(figsDir, "fig2_06_two_phase_vec.png"), 13.4, 11.2);

            b.AddPara("Theo dẫn xuất lý thuyết máy điện hai pha lệch nhau góc không gian ~θ~ và góc thời gian ~β~ trong tài liệu [2, tr. 18] (minh họa đồ thị véctơ tổng hợp sóng thuận ~F~_{1} và sóng ngược ~F~_{2} trích nguyên bản trên Hình 2.7), biên độ của hai sóng sức từ động quay thuận ~F~_{1} và quay ngược ~F~_{2} được xác định chính xác bởi hệ phương trình:");
            b.AddEquation(M.Sys(
                M.Cat(M.VarSub("F", "1"), M.Op("="), M.Frac(M.Txt("1"), M.Txt("2")), M.Sqrt(M.Cat(M.SubSup(M.Var("F"), M.Var("A"), M.Txt("2")), M.Op("+"), M.SubSup(M.Var("F"), M.Var("B"), M.Txt("2")), M.Op("+"), M.Txt("2"), M.VarSub("F", "A"), M.VarSub("F", "B"), M.Txt("cos"), M.Paren(M.Cat(M.Var("θ"), M.Op("−"), M.Var("β")))))),
                M.Cat(M.VarSub("F", "2"), M.Op("="), M.Frac(M.Txt("1"), M.Txt("2")), M.Sqrt(M.Cat(M.SubSup(M.Var("F"), M.Var("A"), M.Txt("2")), M.Op("+"), M.SubSup(M.Var("F"), M.Var("B"), M.Txt("2")), M.Op("+"), M.Txt("2"), M.VarSub("F", "A"), M.VarSub("F", "B"), M.Txt("cos"), M.Paren(M.Cat(M.Var("θ"), M.Op("+"), M.Var("β"))))))
            ), "(2.7) [2]", true);
            b.AddPara("Trong hệ phương trình (2.7), ~F~_{~A~} và ~F~_{~B~} lần lượt là biên độ sức từ động đập mạch của pha A và pha B. Để triệt tiêu hoàn toàn thành phần từ trường quay ngược (~F~_{2} = 0) nhằm thu được từ trường quay tròn lý tưởng, phải đồng thời thỏa mãn ~F~_{~A~} = ~F~_{~B~} và cos(~θ~ + ~β~) = −1, dẫn tới hệ điều kiện chuẩn trong [1, tr. 171], [2, tr. 18]:", false);
            b.AddEquation(M.Sys(
                M.Cat(M.VarSub("F", "A"), M.Op("="), M.VarSub("F", "B"), M.Op("⇔"), M.VarSub("I", "A"), M.VarSub("k", "dqA", true), M.VarSub("W", "A"), M.Op("="), M.VarSub("I", "B"), M.VarSub("k", "dqB", true), M.VarSub("W", "B")),
                M.Cat(M.Var("θ"), M.Op("+"), M.Var("β"), M.Op("="), M.Txt("180°"), M.Txt("   (với  "), M.Var("θ"), M.Op("="), M.Txt("90°  ⇒  "), M.Var("β"), M.Op("="), M.Txt("90°;  "), M.Var("F"), M.Op("="), M.VarSub("F", "A"), M.Txt(")"))
            ), "(2.8) [1], [2]", true);
            b.AddPara("Như vậy, trong thiết kế thực tế của động cơ không đồng bộ một pha khi hai dây quấn ~W~_{~A~} và ~W~_{~B~} đặt vuông góc trong không gian (~θ~ = 90°), từ trường quay tròn đạt được khi sức từ động hai pha bằng nhau và hai dòng điện pha lệch pha thời gian một góc ~β~ = 90° [1, tr. 171], [2, tr. 18].", false);
            b.AddFigure("Hình 2.7:", "Đồ thị véctơ tổng hợp sóng sức từ động quay thuận ~F~_{1} và ngược ~F~_{2} của hệ hai pha lệch góc ~θ~, ~β~ (trích nguyên bản [2, tr. 18]).", Fig(figsDir, "fig2_07_two_phase_diagram.png"), 13.0, 12.2);

            b.AddH3("2.3.2. Hệ phương trình xác định tham số phần tử dịch pha và đồ thị véctơ tụ điện");
            b.AddPara("Xét động cơ một pha mắc nối tiếp phần tử dịch pha có tổng trở ~Z~_{~C~} = ~r~_{~C~} + ~jx~_{~C~} vào mạch dây quấn phụ ~W~_{~B~}. Gọi tỷ số vòng dây hiệu dụng giữa hai pha là ~k~ = (~w~_{~A~}~k~_{dq~A~})/(~w~_{~B~}~k~_{dq~B~}) và tỷ số điện áp nguồn đặt lên hai pha là ~α~ = ~U~_{~A~}/~U~_{~B~}. Theo phương pháp thành phần đối xứng hai pha trong tài liệu [2, tr. 20], để triệt tiêu hoàn toàn thành phần thứ tự ngược (đạt từ trường quay tròn tại chế độ có tổng trở thứ tự thuận pha A là ~Z~_{~A~1} = ~r~_{~A~1} + ~jx~_{~A~1}), các thông số ~r~_{~C~} và ~x~_{~C~} phải thỏa mãn hệ phương trình:");
            b.AddEquation(M.Sys(
                M.Cat(M.Var("α"), M.Sup(M.Var("k"), M.Txt("2")), M.VarSub("r", "A1"), M.Op("+"), M.Var("α"), M.VarSub("r", "C"), M.Op("−"), M.Var("k"), M.VarSub("x", "A1"), M.Op("="), M.Txt("0")),
                M.Cat(M.Var("α"), M.Sup(M.Var("k"), M.Txt("2")), M.VarSub("x", "A1"), M.Op("+"), M.Var("α"), M.VarSub("x", "C"), M.Op("+"), M.Var("k"), M.VarSub("r", "A1"), M.Op("="), M.Txt("0"))
            ), "(2.9) [2]", true);
            b.AddPara("Từ phương trình thứ hai của hệ (2.9) suy ra ~x~_{~C~} = −~k~^{2}~x~_{~A~1} − (~k~/~α~)~r~_{~A~1} < 0. Vì ~x~_{~C~} luôn mang dấu âm nên để đạt từ trường quay tròn, phần tử dịch pha nối tiếp với dây quấn phụ phải là phần tử có tính dung kháng, tức tụ điện ~C~ [2, tr. 20]. Khi nối tiếp điện dung ~C~ với dây quấn phụ, dòng điện dây quấn chính ~I~_{~c~} chậm pha sau điện áp ~U~ còn dòng điện dây quấn phụ ~I~_{~f~} vượt trước điện áp ~U~, giúp góc lệch pha giữa hai dòng điện tiến gần 90° như thể hiện nguyên bản trên đồ thị véctơ Hình 2.8 (Hình 21-6 [1, tr. 324]).", false);
            b.AddFigure("Hình 2.8:", "Đồ thị véctơ động cơ không đồng bộ khi mở máy bằng điện dung (trích nguyên bản Hình 21-6 [1, tr. 324]).", Fig(figsDir, "fig2_08_cap_phasor.png"), 11.2, 12.2);

            b.AddH2("2.4. Nguyên lý tạo từ trường quay ở động cơ vòng ngắn mạch và chu trình làm việc");
            b.AddH3("2.4.1. Đồ thị véctơ từ thông cực chính và phần cực có vòng ngắn mạch");
            b.AddPara("Ở động cơ Stato cực lồi có vòng ngắn mạch ~F~ ôm khoảng 1/3 bề mặt cực từ (Hình 1.11), khi đặt điện áp vào cuộn dây chính, cuộn dây này sinh ra từ trường đập mạch chính ~Φ~_{~c~} [1, tr. 325]. Một phần của từ thông này ký hiệu là ~Φ~'_{~c~} đi xuyên qua vòng ngắn mạch ~F~ và cảm ứng trong vòng ngắn mạch dòng điện ngắn mạch ~I~_{~n~}; dòng điện ~I~_{~n~} lại sinh ra từ thông phản ứng ~Φ~_{~n~}. Từ thông ~Φ~_{~n~} tác dụng với ~Φ~'_{~c~} tạo thành từ thông phụ ~Φ~_{~f~} đi qua phần cực có vòng ngắn mạch theo quan hệ véctơ [1, tr. 325]:");
            b.AddEquation(M.Cat(M.DotSub("Φ", "f"), M.Op("="), M.DotSub("Φ", "c", true), M.Op("+"), M.DotSub("Φ", "n")), "(2.10) [1]", true);
            b.AddPara("Kết quả là dưới phần cực từ không có vòng ngắn mạch có từ thông ~Φ~_{~c~} − ~Φ~'_{~c~} đi qua, còn trong phần cực có vòng ngắn mạch có từ thông ~Φ~_{~f~} đi qua [1, tr. 325]. Như thể hiện nguyên bản trên đồ thị véctơ Hình 2.9 (Hình 21-8 [1, tr. 325]), giữa từ thông ~Φ~_{~c~} − ~Φ~'_{~c~} và từ thông ~Φ~_{~f~} tồn tại một góc lệch pha nhất định về thời gian kết hợp với góc lệch về không gian giữa hai phần mặt cực, tạo nên từ trường quay kéo rôto quay về phía phần cực có đặt vòng ngắn mạch [1, tr. 325]. Vì vị trí vòng ngắn mạch cố định trên cực từ nên loại động cơ này không đảo chiều quay bằng điện được.", false);
            b.AddFigure("Hình 2.9:", "Đồ thị véctơ từ thông của động cơ không đồng bộ một pha có vòng ngắn mạch (trích nguyên bản Hình 21-8 [1, tr. 325]).", Fig(figsDir, "fig2_09_shaded_phasor.png"), 10.2, 13.8);

            b.AddH3("2.4.2. Diễn biến bốn giai đoạn làm việc của động cơ một pha có bộ ngắt ly tâm");
            b.AddPara("Tổng hợp các kết quả phân tích điện – cơ ở Chương 1 và Chương 2, quá trình vận hành từ lúc đóng nguồn đến chế độ làm việc xác lập của động cơ không đồng bộ một pha có bộ ngắt ly tâm diễn ra qua bốn giai đoạn nối tiếp tương ứng với đặc tính mở máy tại Chương 3 (Hình 3.1 đến Hình 3.4), được hệ thống hóa trong Bảng 2.2 [1, tr. 238, 319, 323–324], [2, tr. 21–22].");

            b.AddTable("Bảng 2.2:", "Diễn biến điện – cơ qua bốn giai đoạn làm việc của động cơ IM 1 pha có bộ ngắt ly tâm",
                new[] { "Giai đoạn", "Phạm vi tốc độ / trượt", "Trạng thái mạch điện", "Bản chất vật lý và cân bằng mômen" },
                new[] {
                    new[] { "1. Khởi động", "~n~ = 0 ; ~s~ = 1", "Đóng đồng thời dây quấn chính ~W~_{~A~} và dây quấn phụ ~W~_{~B~} (+ ~R~_{k} hoặc ~C~_{k}); CTLT đóng.", "Hai pha lệch góc không gian – thời gian tạo từ trường quay sinh mômen mở máy ~M~_{kđ} > ~M~_{~c~}." },
                    new[] { "2. Tăng tốc", "0 < ~n~ < 75% ~n~_{1}", "Cả hai dây quấn chính và phụ tiếp tục nối lưới.", "Mômen dư ~M~ − ~M~_{~c~} > 0 kéo rôto tăng tốc dọc theo đặc tính mở máy." },
                    new[] { "3. Cắt dây quấn phụ", "~n~ ≈ 75 ÷ 80% ~n~_{1}", "Bộ ngắt ly tâm tự động cắt dây quấn phụ (hoặc tụ ~C~_{k}) khỏi lưới [1, tr. 319, 324].", "Động cơ chuyển sang đường đặc tính làm việc của dây quấn chính (hoặc ~W~_{~A~} + ~W~_{~B~} + ~C~_{lv})." },
                    new[] { "4. Xác lập", "~s~ = 0,02 ÷ 0,05 (~n~ ≈ 95 ÷ 98% ~n~_{1})", "Chỉ còn dây quấn chính ~W~_{~A~} (hoặc thêm ~W~_{~B~} + ~C~_{lv} ở loại tụ điện làm việc).", "Do ~s~ nhỏ nên ~Φ~_{~A~} > ~Φ~_{~B~}, ~M~ = ~M~_{~A~} − ~M~_{~B~} > 0 cân bằng ổn định với mômen tải ~M~_{~c~} [1, tr. 238, 323]." }
                },
                new[] { 1450, 1850, 2350, 3137 }, "Nguồn: Tổng hợp từ [1, tr. 238, 319, 323–324] và [2, tr. 21–22].", true, 11.5);
        }
    }
}
