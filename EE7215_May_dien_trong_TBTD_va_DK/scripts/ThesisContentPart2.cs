using System;
using System.Collections.Generic;

namespace HaUIThesis
{
    public static partial class ThesisBuilder
    {
        static void BuildChapters3To5AndBackMatter(HaUIDocxBuilder b, string figsDir)
        {
            // =========================================================================
            // CHƯƠNG 3. ĐẶC TÍNH MỞ MÁY, ĐẢO CHIỀU QUAY VÀ ĐIỀU CHỈNH TỐC ĐỘ
            // =========================================================================
            b.AddChapter("CHƯƠNG 3. ĐẶC TÍNH MỞ MÁY, ĐẢO CHIỀU QUAY VÀ ĐIỀU CHỈNH TỐC ĐỘ");

            b.AddH2("3.1. Đánh giá ưu điểm và hạn chế kỹ thuật của động cơ không đồng bộ một pha");
            b.AddH3("3.1.1. Các ưu điểm về kết cấu và khai thác");
            b.AddPara("Động cơ không đồng bộ một pha được ứng dụng rộng rãi trong các thiết bị sinh hoạt và công nghiệp công suất nhỏ nhờ hội tụ nhiều ưu điểm nổi bật được tổng kết trong các giáo trình [1, tr. 230, 319], [2]. Trước hết, động cơ nối trực tiếp vào lưới điện xoay chiều một pha sẵn có mà không yêu cầu nguồn điện ba pha. Về kết cấu cơ điện, rôto thường là loại lồng sóc đơn giản, chắc chắn, không sử dụng vành góp hay chổi than (riêng loại tụ làm việc và vòng ngắn mạch còn không có bộ ngắt ly tâm cơ khí), nhờ đó làm việc bền bỉ và giá thành chế tạo hạ [1, tr. 230, 319].");
            b.AddPara("Ở chế độ làm việc định mức xác lập, hệ số trượt của động cơ khá nhỏ (~s~ = 0,02 ÷ 0,05 hay 1,5 ÷ 5% [1, tr. 238, 254]), nên đặc tính tốc độ ~n~ = ~f~(~P~_{2}) chỉ hơi dốc xuống, bảo đảm tốc độ làm việc gần như ổn định quanh giá trị định mức cho các thiết bị làm việc ở tốc độ không đổi.");

            b.AddH3("3.1.2. Các hạn chế kỹ thuật cố hữu");
            b.AddPara("Bên cạnh những ưu điểm về tính phổ biến và giá thành, các giáo trình [1, tr. 231, 319–323] chỉ rõ bốn hạn chế cơ bản của động cơ không đồng bộ một pha. Thứ nhất, khi chỉ có một dây quấn duy nhất thì mômen khởi động bằng không (~M~ = 0 tại ~s~ = 1), buộc phải bổ sung dây quấn phụ, phần tử dịch pha (~R~_{k}, ~C~_{k}, ~C~_{lv}), bộ ngắt ly tâm hoặc vòng ngắn mạch ~F~ để tự mở máy [1, tr. 319–325].");
            b.AddPara("Thứ hai, khả năng tận dụng vật liệu và năng lực quá tải thấp hơn rõ rệt so với động cơ không đồng bộ ba pha cùng kích thước: công suất lý thuyết chỉ bằng 70% và công suất thực tế đạt khoảng 40% ÷ 50% (ngoại trừ loại động cơ điện kiểu điện dung) [1, tr. 319]. Thứ ba, sự tồn tại đồng thời của từ trường quay ngược ~Φ~_{~B~} sinh mômen hãm ngược −~M~_{~B~} và dòng điện rôto tần số cao ~f~_{2~B~} = (2 − ~s~)~f~_{1}, làm tăng tổn hao, hạ thấp hiệu suất và hệ số công suất cos~φ~ [1, tr. 231, 320, 323]. Thứ tư, đặc tính điều chỉnh tốc độ của động cơ không đồng bộ nói chung không thuận lợi bằng động cơ một chiều, khiến phạm vi ứng dụng trong các bài toán đòi hỏi điều tốc rộng bị hạn chế [1, tr. 231, 291].");

            b.AddH2("3.2. Phân tích năm phương pháp mở máy đặc trưng");
            b.AddPara("Căn cứ vào phần tử tạo lệch pha thời gian trong dây quấn phụ và cơ chế làm việc sau khi mở máy, các tài liệu [1, tr. 324–325] và [2, tr. 20–23] phân loại động cơ không đồng bộ một pha thành năm cấu hình mở máy cơ bản. Sơ đồ nối dây nguyên bản của bốn cấu hình mở máy hai dây quấn theo Hình 21-5 [1, tr. 324] được trình bày tổng quát trước trên Hình 3.1.");
            b.AddFigure("Hình 3.1:", "Các sơ đồ phương pháp mở máy động cơ điện không đồng bộ một pha (trích nguyên bản Hình 21-5 [1, tr. 324]).", Fig(figsDir, "fig3_01_starting_circuits.png"), 15.4, 10.5);

            b.AddH3("3.2.1. Nhóm mở máy có bộ ngắt ly tâm: điện trở mở máy, tụ mở máy và tụ kép");
            b.AddPara("Đặc điểm chung của nhóm thứ nhất là bố trí bộ ngắt điện kiểu ly tâm trong nhánh phụ để tự động cắt dây quấn phụ hoặc tụ khởi động khi tốc độ rôto đạt khoảng 75 ÷ 80% tốc độ đồng bộ ~n~_{1} [1, tr. 319, 324], [2, tr. 21–22].");
            b.AddSubItemHeading("a) Mở máy bằng điện trở phụ R_{k} (pha điện trở)");
            b.AddPara("Trong cấu hình này, điện trở mở máy ~R~_{k} được nối nối tiếp vào dây quấn phụ (Hình 3.1a), hoặc trên thực tế chỉ cần thiết kế sao cho bản thân dây quấn phụ có điện trở tương đối lớn để không cần điện trở ngoài nên kết cấu máy đơn giản [1, tr. 324]. Nhờ chênh lệch trở kháng giữa hai nhánh, dòng điện ~I~_{~f~} và ~I~_{~c~} có một góc lệch pha nhất định sinh mômen mở máy ở mức tương đối nhỏ đến trung bình: theo đồ thị đặc tính chuẩn hóa của tài liệu [2, tr. 21] trên Hình 3.2, mômen khởi động đạt khoảng 150% ÷ 170% mômen định mức và bộ ngắt ly tâm cắt dây quấn phụ tại khoảng 80% tốc độ đồng bộ.");
            b.AddFigure("Hình 3.2:", "Sơ đồ nguyên lý, đồ thị véctơ và đặc tính cơ động cơ với điện trở khởi động (trích nguyên bản [2, tr. 21]).", Fig(figsDir, "fig3_02_curve_res.png"), 15.2, 8.2);

            b.AddSubItemHeading("b) Mở máy bằng tụ điện khởi động C_{k} (Capacitor Start — CS)");
            b.AddPara("Thay điện trở phụ bằng tụ điện mở máy ~C~_{k} mắc nối tiếp với dây quấn phụ và bộ ngắt ly tâm (Hình 3.1b) cho phép đưa góc lệch pha giữa dòng điện dây quấn chính và dây quấn phụ tiến gần 90° (Hình 2.8), tạo ra mômen mở máy rất lớn trong khi giảm dòng mở máy [1, tr. 324]. Trên đồ thị đặc tính chuẩn hóa của tài liệu [2, tr. 21] thể hiện tại Hình 3.3, mômen khởi động đạt mức lớn nhất trong năm cấu hình (khoảng 340% ÷ 350% mômen định mức); tại khoảng 80% tốc độ đồng bộ, công tắc ly tâm ngắt nhánh tụ và dây quấn phụ để động cơ chạy xác lập với dây quấn chính.");
            b.AddFigure("Hình 3.3:", "Sơ đồ nguyên lý, đồ thị véctơ và đặc tính cơ động cơ với tụ khởi động (trích nguyên bản [2, tr. 21]).", Fig(figsDir, "fig3_03_curve_cs.png"), 15.2, 8.5);

            b.AddSubItemHeading("c) Mở máy bằng tụ điện khởi động và tụ làm việc (tụ kép — CSR)");
            b.AddPara("Để đạt được đồng thời mômen mở máy lớn và tính năng làm việc xác lập tốt, nhánh dây quấn phụ được mắc song song cả tụ làm việc ~C~_{lv} lẫn nhánh tụ mở máy ~C~_{k} nối qua bộ ngắt ly tâm (Hình 3.1d) [1, tr. 324]. Khi khởi động, cả hai tụ cùng làm việc tạo mômen khởi động lớn (trên đồ thị đặc tính [2, tr. 22] ở Hình 3.4 đạt khoảng 190% ÷ 200% mômen định mức, cực đại khoảng 240% ~M~_{đm}); khi tốc độ đạt khoảng 80% ~n~_{1}, bộ ngắt ly tâm cắt tụ ~C~_{k} còn tụ ~C~_{lv} tiếp tục duy trì cùng dây quấn phụ giúp động cơ có hiệu suất và hệ số công suất cao ở chế độ định mức.");
            b.AddFigure("Hình 3.4:", "Sơ đồ đấu nối và đặc tính cơ động cơ với tụ khởi động và tụ làm việc (trích nguyên bản [2, tr. 22]).", Fig(figsDir, "fig3_04_curve_csr.png"), 15.4, 6.5);

            b.AddH3("3.2.2. Nhóm không dùng bộ ngắt ly tâm: tụ làm việc và vòng ngắn mạch");
            b.AddPara("Nhóm thứ hai bỏ bộ ngắt điện kiểu ly tâm trong kết cấu nhằm đơn giản hóa cơ khí và nâng cao độ tin cậy vận hành [1, tr. 324–325], [2, tr. 22–23].");
            b.AddSubItemHeading("a) Động cơ với tụ điện làm việc C_{lv} (Permanent Split Capacitor — PSC)");
            b.AddPara("Cấu hình tụ điện làm việc đấu nối tiếp thường trực một tụ điện ~C~_{lv} với dây quấn phụ mà không sử dụng công tắc ly tâm (Hình 3.1c) [1, tr. 324]. Nhờ dây quấn phụ và tụ ~C~_{lv} luôn tham gia tạo từ trường quay gần tròn ở chế độ định mức, động cơ có hệ số công suất, hiệu suất và khả năng tận dụng công suất tốt hơn các động cơ chỉ chạy một dây quấn chính [1, tr. 319, 324]. Tuy nhiên, do điện dung ~C~_{lv} chọn cho chế độ làm việc định mức nên mômen mở máy khá thấp: theo đồ thị đặc tính [2, tr. 22] trên Hình 3.5 chỉ đạt khoảng 55% ÷ 60% mômen định mức.");
            b.AddFigure("Hình 3.5:", "Sơ đồ đấu nối và đặc tính cơ động cơ với tụ điện làm việc (trích nguyên bản [2, tr. 22]).", Fig(figsDir, "fig3_05_curve_psc.png"), 15.4, 6.5);

            b.AddSubItemHeading("b) Động cơ có vòng ngắn mạch (Shaded-Pole Motor)");
            b.AddPara("Động cơ vòng ngắn mạch tạo từ trường quay nhờ vòng ngắn mạch ~F~ ôm khoảng 1/3 bề mặt cực từ Stato (Hình 1.11 và Hình 2.9), loại bỏ hoàn toàn dây quấn phụ, tụ điện và bộ ngắt ly tâm [1, tr. 325]. Kết cấu này hết sức đơn giản và bền bỉ nhưng do tổn hao trên vòng ngắn mạch lớn nên mômen khởi động đạt mức thấp nhất trong năm loại (khoảng 35% ÷ 40% mômen định mức theo đồ thị [2, tr. 23] trên Hình 3.6), hiệu suất thấp và không đảo chiều quay được.");
            b.AddFigure("Hình 3.6:", "Cấu trúc cực từ và đặc tính cơ động cơ có vòng ngắn mạch (trích nguyên bản [2, tr. 23]).", Fig(figsDir, "fig3_06_curve_shaded.png"), 15.4, 6.5);

            b.AddH3("3.2.3. Tổng hợp đối chiếu chỉ tiêu năm phương pháp mở máy");
            b.AddPara("Trên cơ sở sơ đồ nguyên bản Hình 3.1 và năm đường đặc tính cơ chuẩn hóa trên Hình 3.2 đến Hình 3.6, Bảng 3.1 đối chiếu tổng hợp đặc điểm kết cấu, trị số mômen khởi động đọc trực tiếp từ đồ thị [2, tr. 21–23] và tính năng làm việc của năm phương pháp mở máy [1, tr. 324–325].");

            b.AddTable("Bảng 3.1:", "So sánh năm phương pháp mở máy động cơ không đồng bộ một pha",
                new[] { "Phương pháp mở máy", "Cấu hình phần tử mở máy & bộ ngắt", "Mômen mở máy ~M~_{kđ} (từ đồ thị [2])", "Đặc điểm vận hành xác lập [1], [2]" },
                new[] {
                    new[] { "1. Điện trở mở máy (~R~_{k})", "Dây quấn phụ có ~r~ lớn (hoặc thêm ~R~_{k}) + CTLT cắt ở 75 ÷ 80% ~n~_{1}.", "≈ 150 ÷ 170% ~M~_{đm} (Hình 3.2).", "Kết cấu đơn giản, không dùng tụ; xác lập chạy riêng dây quấn chính." },
                    new[] { "2. Tụ điện mở máy (~C~_{k})", "Dây quấn phụ + tụ ~C~_{k} + CTLT cắt ở 75 ÷ 80% ~n~_{1}.", "≈ 340 ÷ 350% ~M~_{đm} (lớn nhất, Hình 3.3).", "Mômen mở máy rất lớn nhờ lệch pha gần 90°; xác lập chạy dây quấn chính." },
                    new[] { "3. Tụ điện làm việc (~C~_{lv})", "Dây quấn phụ + tụ ~C~_{lv} nối thường trực; không dùng CTLT.", "≈ 55 ÷ 60% ~M~_{đm} (thấp, Hình 3.5).", "Từ trường làm việc gần tròn, hiệu suất và cos~φ~ cao, độ tin cậy cơ khí cao." },
                    new[] { "4. Tụ kép (~C~_{k} và ~C~_{lv})", "Dây quấn phụ + ~C~_{lv} thường trực // (~C~_{k} + CTLT cắt ở 75 ÷ 80% ~n~_{1}).", "≈ 190 ÷ 200% ~M~_{đm}, đỉnh ≈ 240% (Hình 3.4).", "Kết hợp đồng thời mômen mở máy lớn và hiệu suất, cos~φ~ xác lập cao nhất." },
                    new[] { "5. Vòng ngắn mạch (~F~)", "Stato cực lồi + vòng ngắn mạch ~F~ ôm ≈ 1/3 cực; không CTLT.", "≈ 35 ÷ 40% ~M~_{đm} (thấp nhất, Hình 3.6).", "Kết cấu cực đơn giản, tổn hao vòng ~F~ lớn, không đảo chiều quay được." }
                },
                new[] { 1700, 2350, 1950, 2787 }, "Nguồn: Tổng hợp trực tiếp từ [1, tr. 319, 324–325] và đồ thị đặc tính [2, tr. 21–23].", true, 10.5);

            b.AddH2("3.3. Nguyên tắc đảo chiều quay và các phương pháp điều chỉnh tốc độ");
            b.AddH3("3.3.1. Nguyên tắc đảo chiều quay động cơ không đồng bộ một pha");
            b.AddPara("Từ điều kiện tổng hợp từ trường quay hai pha (2.8), chiều quay của từ trường trong khe hở không khí do dấu góc lệch pha thời gian giữa dòng điện dây quấn chính ~I~_{~A~} và dòng điện dây quấn phụ ~I~_{~B~} quyết định [2, tr. 18]. Vì vậy, đối với động cơ không đồng bộ một pha có hai dây quấn, muốn đảo chiều quay thì đảo hai đầu nối của dây quấn phụ ~W~_{~B~} (hoặc đảo hai đầu nối của dây quấn chính ~W~_{~A~}, không đảo đồng thời cả hai) để đổi dấu góc pha tương đối giữa hai sức từ động. Riêng với các động cơ có bộ ngắt ly tâm, chỉ thực hiện đảo chiều sau khi rôto giảm tốc hoặc dừng hẳn để tiếp điểm ly tâm đóng lại đưa dây quấn phụ vào mạch. Đối với động cơ vòng ngắn mạch, từ trường quay luôn dịch chuyển theo chiều cố định từ phần cực không có vòng ngắn mạch sang phần cực mang vòng ngắn mạch ~F~ nên không thể đảo chiều quay bằng cách đổi dây nối [1, tr. 325].");

            b.AddH3("3.3.2. Các phương pháp điều chỉnh tốc độ trên mạch Stato");
            b.AddPara("Xuất phát từ biểu thức tốc độ quay của động cơ điện không đồng bộ trong giáo trình [1, tr. 291, 294]:");
            b.AddEquation(M.Cat(M.Var("n"), M.Op("="), M.VarSub("n", "1"), M.Paren(M.Cat(M.Txt("1"), M.Op("−"), M.Var("s"))), M.Op("="), M.Frac(M.Cat(M.Txt("60"), M.VarSub("f", "1")), M.Var("p")), M.Paren(M.Cat(M.Txt("1"), M.Op("−"), M.Var("s")))), "(3.1) [1]", true);
            b.AddPara("Vì động cơ không đồng bộ một pha sử dụng rôto lồng sóc nên không thể điều chỉnh tốc độ trên mạch rôto (thay đổi điện trở rôto hoặc nối cấp) mà chỉ thực hiện các phương pháp điều chỉnh trên mạch Stato gồm: thay đổi tần số nguồn điện ~f~_{1}, thay đổi số đôi cực ~p~ và thay đổi điện áp đưa vào dây quấn Stato ~U~_{1} [1, tr. 291–297].", false);

            b.AddSubItemHeading("a) Điều chỉnh tốc độ bằng thay đổi tần số nguồn điện f_{1}");
            b.AddPara("Thay đổi tần số nguồn điện ~f~_{1} làm thay đổi trực tiếp tốc độ đồng bộ ~n~_{1} = 60~f~_{1}/~p~, cho phép điều chỉnh tốc độ bằng phẳng trong phạm vi rộng [1, tr. 294]. Khi bỏ qua ảnh hưởng của điện trở Stato ~r~_{1}, mômen cực đại của động cơ không đồng bộ xác định theo [1, tr. 294, CT (19-5)]:");
            b.AddEquation(M.Cat(M.VarSub("M", "max", true), M.Op("="), M.Var("C"), M.Frac(M.SubSup(M.Var("U"), M.Txt("1"), M.Txt("2")), M.SubSup(M.Var("f"), M.Txt("1"), M.Txt("2")))), "(3.2) [1]", true);
            b.AddPara("Để bảo toàn năng lực quá tải ~M~'_{max}/~M~' = ~M~_{max}/~M~ khi đổi tần số từ ~f~_{1} sang ~f~'_{1}, điện áp nguồn ~U~'_{1} phải điều chỉnh đồng thời với tần số theo quy luật tổng quát và các trường hợp phụ tải đặc trưng trong giáo trình [1, tr. 294–295, CT (19-6)–(19-9)]:", false);
            b.AddEquation(M.Cat(M.Frac(M.PrimeSub("U", "1"), M.VarSub("U", "1")), M.Op("="), M.Frac(M.PrimeSub("f", "1"), M.VarSub("f", "1")), M.Sqrt(M.Frac(M.Sup(M.Var("M"), M.Op("′")), M.Var("M"))), M.Txt("   ;   "), M.Var("M"), M.Txt(" = const:  "), M.Frac(M.PrimeSub("U", "1"), M.VarSub("U", "1")), M.Op("="), M.Frac(M.PrimeSub("f", "1"), M.VarSub("f", "1"))), "(3.3) [1]", true);
            b.AddPara("Cụ thể, với tải có mômen không đổi (như máy cắt gọt kim loại) cần giữ ~U~'_{1}/~U~_{1} = ~f~'_{1}/~f~_{1} [CT (19-7)]; với tải có công suất cơ không đổi cần giữ ~U~'_{1}/~U~_{1} = (~f~'_{1}/~f~_{1})^{1/2} [CT (19-8)]; còn với tải có mômen tỷ lệ bình phương tốc độ (như quạt gió) cần giữ ~U~'_{1}/~U~_{1} = (~f~'_{1}/~f~_{1})^{2} [CT (19-9)] [1, tr. 294–295]. Hình 3.7 trích nguyên bản sơ đồ nguyên lý điều chỉnh tốc độ động cơ không đồng bộ dùng biến tần nghịch lưu áp theo Hình 19-13 [1, tr. 296] (minh họa tổng quát trên động cơ không đồng bộ). Khi vận dụng cho động cơ một pha, cần lưu ý không chạy tần số thấp đối với loại có bộ ngắt ly tâm để tránh tình trạng bộ ngắt đóng lại ở tốc độ thấp.", false);
            b.AddFigure("Hình 3.7:", "Sơ đồ nguyên lý điều chỉnh tốc độ động cơ không đồng bộ dùng biến tần nghịch lưu áp (trích nguyên bản Hình 19-13 [1, tr. 296]).", Fig(figsDir, "fig3_07_inverter.png"), 15.4, 7.0);

            b.AddSubItemHeading("b) Điều chỉnh tốc độ bằng thay đổi số đôi cực p");
            b.AddPara("Do tốc độ đồng bộ tỷ lệ nghịch với số đôi cực ~p~, việc thay đổi cách đấu dây quấn Stato (đổi chiều dòng điện trong một nửa số bối dây để đạt hai tốc độ theo tỷ lệ 2 : 1, hoặc đặt hai dây quấn độc lập trong rãnh Stato đạt tỷ lệ 4 : 3 hay 6 : 5) cho phép điều chỉnh tốc độ động cơ rôto lồng sóc theo từng cấp rời rạc với hiệu suất tốt, nhưng không điều chỉnh bằng phẳng được và kết cấu dây quấn phức tạp hơn [1, tr. 291–292].");

            b.AddSubItemHeading("c) Điều chỉnh tốc độ bằng thay đổi điện áp đưa vào Stato U_{1}");
            b.AddPara("Khi giảm điện áp đặt vào dây quấn Stato xuống mức ~U~_{1} = ~xU~_{đm} (với 0 < ~x~ < 1), mômen của động cơ không đồng bộ giảm theo bình phương hệ số điện áp ~x~ [1, tr. 296]:");
            b.AddEquation(M.Cat(M.Var("M"), M.Op("="), M.Sup(M.Var("x"), M.Txt("2")), M.VarSub("M", "đm", true), M.Txt("    (với  "), M.VarSub("U", "1"), M.Op("="), M.Var("x"), M.VarSub("U", "đm", true), M.Txt(",  0 < "), M.Var("x"), M.Txt(" < 1)")), "(3.4) [1]", true);
            b.AddPara("Với phụ tải có mômen cản bằng mômen định mức (~M~_{~c~} = ~M~_{đm}), khi điện áp giảm xuống ~x~ lần thì dòng điện tăng 1/~x~ lần và hệ số trượt tăng 1/~x~^{2} lần, cho biểu thức tốc độ theo [1, tr. 297, CT (19-10)]:", false);
            b.AddEquation(M.Cat(M.Var("n"), M.Op("="), M.VarSub("n", "1"), M.Paren(M.Cat(M.Txt("1"), M.Op("−"), M.Frac(M.Var("s"), M.Sup(M.Var("x"), M.Txt("2")))))), "(3.5) [1]", true);
            b.AddPara("Theo ví dụ tính toán trong giáo trình [1, tr. 297, Hình 19-14], xét động cơ có ~M~_{max}/~M~_{đm} = 2 và hệ số trượt định mức ~s~_{đm} = 0,04, từ công thức Klôx (4.9) tìm được ~s~_{m} = 0,15. Khi kéo tải ~M~_{~c~} = ~M~_{đm}, giới hạn làm việc ổn định là ~n~_{m} = 0,85 ~n~_{1} tại điện áp nhỏ nhất ~U~_{1} = 0,707 ~U~_{đm}, nghĩa là phạm vi điều chỉnh tốc độ lớn nhất chỉ đạt 15% trong khi tổn hao đồng rôto tăng lên đáng kể (Hình 3.8). Do đó, phương pháp giảm điện áp Stato (thực hiện bằng bộ biến đổi điện áp xoay chiều dùng tiristo mắc song song ngược như minh họa tổng quát trên Hình 3.9, Hình 19-15 [1, tr. 297]) chỉ thích hợp với các phụ tải có mômen cản giảm theo tốc độ như quạt gió [1, tr. 296–297]. Bảng 3.2 tổng hợp so sánh ba phương pháp điều chỉnh tốc độ trên mạch Stato.", false);
            b.AddFigure("Hình 3.8:", "Đặc tính cơ khi điều chỉnh tốc độ bằng giảm điện áp Stato (trích nguyên bản Hình 19-14 [1, tr. 297]).", Fig(figsDir, "fig3_08_voltage_curves.png"), 13.6, 10.6);
            b.AddFigure("Hình 3.9:", "Sơ đồ nguyên lý điều chỉnh tốc độ bằng bộ biến đổi điện áp xoay chiều dùng tiristo (trích nguyên bản Hình 19-15 [1, tr. 297]).", Fig(figsDir, "fig3_09_thyristor_reg.png"), 14.6, 8.8);

            b.AddTable("Bảng 3.2:", "So sánh ba phương pháp điều chỉnh tốc độ trên mạch Stato của động cơ KĐB rôto lồng sóc",
                new[] { "Phương pháp điều chỉnh", "Quy luật điều khiển chính [1]", "Phạm vi và độ bằng phẳng", "Đặc điểm tổn hao và ứng dụng" },
                new[] {
                    new[] { "Thay đổi tần số ~f~_{1}", "Giữ ~U~'_{1}/~U~_{1} theo CT (3.3) và CT (19-7)–(19-9) [1, tr. 294–295].", "Điều chỉnh bằng phẳng, dải rộng, giữ vững năng lực quá tải.", "Hiệu suất cao; thiết bị biến tần đắt; tránh chạy tần số thấp với loại có CTLT." },
                    new[] { "Thay đổi số đôi cực ~p~", "Đổi cách nối dây quấn Stato (tỷ lệ 2:1) hoặc đặt hai dây quấn độc lập [1, tr. 292].", "Điều chỉnh nhảy cấp rời rạc (2, 3 hoặc 4 tốc độ).", "Tổn hao nhỏ, hiệu suất tốt; kết cấu dây quấn Stato phức tạp hơn." },
                    new[] { "Thay đổi điện áp ~U~_{1}", "~M~ = ~x~^{2}~M~_{đm}, ~n~ = ~n~_{1}(1 − ~s~/~x~^{2}) theo CT (3.4)–(3.5) [1, tr. 296–297].", "Phạm vi rất hẹp (tối đa 15% với tải ~M~_{đm}), đặc tính mềm dần.", "Tổn hao trượt rôto lớn; chỉ thích hợp với phụ tải như quạt gió." }
                },
                new[] { 1800, 2250, 2250, 2487 }, "Nguồn: Tổng hợp trực tiếp từ [1, tr. 291–297].", true, 11.5);

            // =========================================================================
            // CHƯƠNG 4. MÔ HÌNH TOÁN HỌC, MẠCH ĐIỆN THAY THẾ VÀ QUAN HỆ NĂNG LƯỢNG
            // =========================================================================
            b.AddChapter("CHƯƠNG 4. MÔ HÌNH TOÁN HỌC, MẠCH ĐIỆN THAY THẾ VÀ QUAN HỆ NĂNG LƯỢNG");

            b.AddH2("4.1. Hệ phương trình điện từ cơ bản và mạch điện thay thế");
            b.AddH3("4.1.1. Phương trình cân bằng điện áp Stato và mạch từ hóa thuận – ngược");
            b.AddPara("Xét động cơ không đồng bộ một pha làm việc xác lập chỉ với một dây quấn chính nối vào lưới điện áp ~U~_{1} (sau khi đã cắt dây quấn phụ). Theo thuyết hai từ trường quay ở Chương 2, từ trường đập mạch trong khe hở không khí tương đương với hai từ trường quay thuận ~Φ~_{~A~} (trượt ~s~) và ngược ~Φ~_{~B~} (trượt 2 − ~s~). Hai từ thông quay này cảm ứng trong cùng dây quấn Stato hai sức điện động tần số ~f~_{1} là ~E~_{1~A~} và ~E~_{1~B~} [1, tr. 321].");
            b.AddPara("Phương trình cân bằng điện áp của dây quấn Stato có điện trở ~r~_{1} và điện kháng tản ~x~_{1} được viết theo giáo trình [1, tr. 321, CT (21-3)]:");
            b.AddEquation(M.Cat(M.DotSub("U", "1"), M.Op("="), M.Op("−"), M.DotSub("E", "1A"), M.Op("−"), M.DotSub("E", "1B"), M.Op("+"), M.DotSub("I", "1"), M.Paren(M.Cat(M.VarSub("r", "1"), M.Op("+"), M.Var("j"), M.VarSub("x", "1")))), "(4.1) [1]", true);
            b.AddPara("Hai sức điện động ~E~_{1~A~} và ~E~_{1~B~} liên hệ với các dòng điện từ hóa nhánh thuận ~I~_{0~A~} và nhánh ngược ~I~_{0~B~} thông qua tổng trở mạch kích từ ~Z~_{~m~} = ~r~_{~m~} + ~jx~_{~m~} theo [1, tr. 322, CT (21-4)]:", false);
            b.AddEquation(M.Sys(
                M.Cat(M.DotSub("E", "1A"), M.Op("="), M.Op("−"), M.DotSub("I", "0A"), M.VarSub("Z", "m")),
                M.Cat(M.DotSub("E", "1B"), M.Op("="), M.Op("−"), M.DotSub("I", "0B"), M.VarSub("Z", "m"))
            ), "(4.2) [1]", true);
            b.AddPara("trong đó ~Z~_{~m~} = ~r~_{~m~} + ~jx~_{~m~} là tổng trở mạch kích từ, còn ~I~_{0~A~} và ~I~_{0~B~} là các dòng điện từ hóa sinh ra từ trường thuận ~Φ~_{~A~} và từ trường nghịch ~Φ~_{~B~} [1, tr. 322].", false);

            b.AddH3("4.1.2. Phương trình mạch rôto, cân bằng sức từ động và mạch điện thay thế");
            b.AddPara("Sau khi quy đổi các đại lượng mạch rôto về phía dây quấn Stato (ký hiệu dấu phẩy ′), hệ phương trình cân bằng sức điện động trong mạch rôto ứng với hai từ trường quay thuận (hệ số trượt ~s~) và ngược (hệ số trượt 2 − ~s~) được viết theo [1, tr. 322, CT (21-5)]:");
            b.AddEquation(M.Sys(
                M.Cat(M.DotSub("E", "2A", true), M.Op("="), M.DotSub("I", "2A", true), M.Paren(M.Cat(M.Frac(M.PrimeSub("r", "2"), M.Var("s")), M.Op("+"), M.Var("j"), M.PrimeSub("x", "2"))), M.Op("="), M.DotSub("E", "1A")),
                M.Cat(M.DotSub("E", "2B", true), M.Op("="), M.DotSub("I", "2B", true), M.Paren(M.Cat(M.Frac(M.PrimeSub("r", "2"), M.Cat(M.Txt("2"), M.Op("−"), M.Var("s"))), M.Op("+"), M.Var("j"), M.PrimeSub("x", "2"))), M.Op("="), M.DotSub("E", "1B"))
            ), "(4.3) [1]", true);
            b.AddPara("trong đó ~r~'_{2} và ~x~'_{2} là điện trở và điện kháng tản của mạch rôto đã quy đổi về Stato [1, tr. 322]. Theo quy đổi rôto lồng sóc có ~Z~_{2} thanh dẫn trong [1, tr. 242] (coi rôto lồng sóc như dây quấn nhiều pha có số pha ~m~_{2} = ~Z~_{2}, số vòng dây mỗi pha ~w~_{2} = 1/2 và hệ số dây quấn ~k~_{dq2} = 1), các hệ số quy đổi sức điện động ~k~_{~e~}, dòng điện ~k~_{~i~} và tổng trở ~k~ = ~k~_{~e~}~k~_{~i~} bằng:", false);
            b.AddEquation(M.Cat(M.VarSub("k", "e"), M.Op("="), M.Txt("2"), M.VarSub("w", "1"), M.VarSub("k", "dq1", true), M.Txt("  ;   "), M.VarSub("k", "i"), M.Op("="), M.Frac(M.Cat(M.Txt("2"), M.VarSub("m", "1"), M.VarSub("w", "1"), M.VarSub("k", "dq1", true)), M.VarSub("Z", "2")), M.Txt("  ;   "), M.Var("k"), M.Op("="), M.Frac(M.Cat(M.Txt("4"), M.VarSub("m", "1")), M.VarSub("Z", "2")), M.Sup(M.Paren(M.Cat(M.VarSub("w", "1"), M.VarSub("k", "dq1", true))), M.Txt("2"))), "(4.4) [1]", true);
            b.AddPara("Dòng điện Stato ~I~_{1} đồng thời cân bằng sức từ động với cả hai hệ dòng điện rôto thuận ~I~'_{2~A~} và nghịch ~I~'_{2~B~} theo hệ phương trình cân bằng sức từ động [1, tr. 322, CT (21-6)]:", false);
            b.AddEquation(M.Sys(
                M.Cat(M.DotSub("I", "1"), M.Op("="), M.DotSub("I", "0A"), M.Op("+"), M.Paren(M.Cat(M.Op("−"), M.DotSub("I", "2A", true)))),
                M.Cat(M.DotSub("I", "1"), M.Op("="), M.DotSub("I", "0B"), M.Op("+"), M.Paren(M.Cat(M.Op("−"), M.DotSub("I", "2B", true))))
            ), "(4.5) [1]", true);
            b.AddPara("Từ các hệ phương trình (4.1)–(4.5), ta vẽ được mạch điện thay thế chính xác của động cơ không đồng bộ một pha gồm tổng trở dây quấn Stato (~r~_{1} + ~jx~_{1}) mắc nối tiếp với hai nhánh song song của mạch thuận (A) và mạch nghịch (B) đặt nối tiếp nhau, như trích nguyên bản Hình 21-4 [1, tr. 322] trên Hình 4.1.", false);
            b.AddFigure("Hình 4.1:", "Mạch điện thay thế động cơ điện không đồng bộ một pha (trích nguyên bản Hình 21-4 [1, tr. 322]).", Fig(figsDir, "fig4_01_equiv_circuit.png"), 15.4, 6.5);

            b.AddPara("Ký hiệu tổng trở nhánh rôto thuận ~Z~'_{2~A~} = ~r~'_{2}/~s~ + ~jx~'_{2} và tổng trở nhánh rôto nghịch ~Z~'_{2~B~} = ~r~'_{2}/(2 − ~s~) + ~jx~'_{2}, từ mạch điện thay thế Hình 4.1 suy ra biểu thức sức điện động hai nhánh theo dòng điện Stato ~I~_{1} [1, tr. 322, CT (21-7)]:");
            b.AddEquation(M.Sys(
                M.Cat(M.DotSub("E", "2A", true), M.Op("="), M.DotSub("E", "1A"), M.Op("="), M.DotSub("I", "1"), M.Frac(M.Txt("1"), M.Cat(M.Txt("1/"), M.VarSub("Z", "m"), M.Op("+"), M.Txt("1/"), M.PrimeSub("Z", "2A")))),
                M.Cat(M.DotSub("E", "2B", true), M.Op("="), M.DotSub("E", "1B"), M.Op("="), M.DotSub("I", "1"), M.Frac(M.Txt("1"), M.Cat(M.Txt("1/"), M.VarSub("Z", "m"), M.Op("+"), M.Txt("1/"), M.PrimeSub("Z", "2B"))))
            ), "(4.6) [1]", true);
            b.AddPara("Khi cả hai dây quấn chính ~W~_{~A~} và dây quấn phụ ~W~_{~B~} cùng nối lưới (lúc mở máy hoặc ở động cơ điện dung có tụ làm việc), việc giải tích mạch được thực hiện bằng phương pháp thành phần đối xứng hai pha, phân tách dòng điện mỗi pha thành thành phần thứ tự thuận và thứ tự ngược [2, tr. 19]:", true);
            b.AddEquation(M.Sys(
                M.Cat(M.DotSub("I", "A"), M.Op("="), M.DotSub("I", "A1"), M.Op("+"), M.DotSub("I", "A2")),
                M.Cat(M.DotSub("I", "B"), M.Op("="), M.DotSub("I", "B1"), M.Op("+"), M.DotSub("I", "B2"))
            ), "(4.7) [2]", true);
            b.AddPara("Khi chọn điện dung ~C~ thỏa mãn hệ (2.9), thành phần thứ tự ngược bị triệt tiêu (~I~_{~A~2} = 0, ~I~_{~B~2} = 0) giúp máy vận hành với từ trường quay tròn đối xứng [2, tr. 19–20]. Hình 4.2 và Hình 4.3 trích nguyên bản mô hình phân tách thành phần đối xứng hai pha cùng sơ đồ thay thế thành phần thứ tự thuận cho Pha A và Pha B mang tụ điện ~C~ từ tài liệu [2, tr. 19].", false);
            b.AddFigure("Hình 4.2:", "Phân tích thành phần đối xứng hai pha cho động cơ một pha (trích nguyên bản [2, tr. 19]).", Fig(figsDir, "fig4_02_sym_components.png"), 15.2, 8.2);
            b.AddFigure("Hình 4.3:", "Sơ đồ thay thế thành phần thứ tự thuận cho Pha A và Pha B mang tụ điện ~C~ (trích nguyên bản [2, tr. 19]).", Fig(figsDir, "fig4_03_two_phase_equiv.png"), 15.2, 10.5);

            b.AddH2("4.2. Biểu thức mômen điện từ và phân tích theo hệ số trượt");
            b.AddH3("4.2.1. Biểu thức mômen tổng, công thức Klôx và điều kiện ổn định tĩnh");
            b.AddPara("Trên mạch điện thay thế Hình 4.1, công suất điện từ ở nhánh thuận và nhánh nghịch lần lượt bằng ~I~'^{2}_{2~A~}(~r~'_{2}/~s~) và ~I~'^{2}_{2~B~}[~r~'_{2}/(2 − ~s~)]. Chia công suất điện từ cho tốc độ góc đồng bộ ~ω~_{1} = 2~πf~_{1}/~p~ [1, tr. 246–247, 323], ta thu được biểu thức mômen tổng hợp của động cơ không đồng bộ một pha theo [1, tr. 323, CT (21-8)]:");
            b.AddEquation(M.Cat(M.Var("M"), M.Op("="), M.VarSub("M", "A"), M.Op("+"), M.Paren(M.Cat(M.Op("−"), M.VarSub("M", "B"))), M.Op("="), M.Frac(M.Txt("1"), M.VarSub("ω", "1")), M.Paren(M.Cat(M.PrimeSubSq("I", "2A"), M.Frac(M.PrimeSub("r", "2"), M.Var("s")), M.Op("−"), M.PrimeSubSq("I", "2B"), M.Frac(M.PrimeSub("r", "2"), M.Cat(M.Txt("2"), M.Op("−"), M.Var("s")))), "[", "]")), "(4.8) [1]", true);
            b.AddPara("Cần lưu ý về thống nhất ký hiệu rằng tại CT (21-8) [1, tr. 323], giáo trình viết tắt tốc độ góc đồng bộ là ~ω~; nhằm phân biệt rõ với tốc độ góc cơ của rôto ~ω~ = 2~πn~/60 định nghĩa ở Chương 16 [1, tr. 246, CT (16-32)], tiểu luận viết tường minh ~ω~_{1} = 2~πn~_{1}/60 = 2~πf~_{1}/~p~.", false);
            b.AddPara("Khi bỏ qua ảnh hưởng điện trở Stato ~r~_{1} ở máy thông thường có ~s~_{m} = 0,1 ÷ 0,2, quan hệ giữa mômen và hệ số trượt tuân theo biểu thức Klôx (Kloss) rút gọn kèm hệ số năng lực quá tải ~k~_{~m~} theo [1, tr. 250, CT (16-44)]:", true);
            b.AddEquation(M.Cat(M.Frac(M.Var("M"), M.VarSub("M", "max", true)), M.Op("="), M.Frac(M.Txt("2"), M.Cat(M.Frac(M.Var("s"), M.VarSub("s", "m")), M.Op("+"), M.Frac(M.VarSub("s", "m"), M.Var("s")))), M.Txt("   ;    "), M.VarSub("k", "m"), M.Op("="), M.Frac(M.VarSub("M", "max", true), M.VarSub("M", "đm", true))), "(4.9) [1]", true);
            b.AddPara("Tại điểm làm việc giao nhau giữa đường đặc tính mômen động cơ ~M~(~s~) và mômen cản của tải ~M~_{~c~}(~s~), điều kiện làm việc ổn định tĩnh đòi hỏi d~M~/d~s~ > d~M~_{~c~}/d~s~ (tương đương d~M~_{~c~}/d~n~ > d~M~/d~n~), tức điểm làm việc phải nằm trên phần đặc tính 0 < ~s~ < ~s~_{m} [1, tr. 251]. Ngoài sóng cơ bản, các sóng điều hòa bậc cao (như sóng bậc 5 quay nghịch, bậc 7 quay thuận và sóng điều hòa răng) sinh ra mômen phụ không đồng bộ và đồng bộ gây lõm đặc tính mở máy, chấn động và tạp âm; đây là lý do trực tiếp phải dùng rãnh chéo một bước răng trên rôto lồng sóc công suất nhỏ như đã nêu tại Mục 1.3.1 [1, tr. 251–254].", false);

            b.AddH3("4.2.2. Đối chứng chế độ đứng yên – xác lập và ảnh hưởng của điện trở rôto");
            b.AddPara("Các biểu thức (4.6) và (4.8) giải thích chặt chẽ hai chế độ làm việc đặc trưng của động cơ không đồng bộ một pha [1, tr. 323]. Khi rôto đứng yên (~n~ = 0, ~s~ = 1), tổng trở hai nhánh thuận và nghịch bằng nhau nên sức điện động và từ thông hai nhánh bằng nhau, từ trường tổng thuần đập mạch khiến mômen tổng triệt tiêu [1, tr. 323]:");
            b.AddEquation(M.Stack(
                M.Cat(M.Var("s"), M.Op("="), M.Txt("1"), M.Op("⇒"), M.Frac(M.PrimeSub("r", "2"), M.Var("s")), M.Op("="), M.Frac(M.PrimeSub("r", "2"), M.Cat(M.Txt("2"), M.Op("−"), M.Var("s"))), M.Op("⇒"), M.PrimeSub("Z", "2A"), M.Op("="), M.PrimeSub("Z", "2B")),
                M.Cat(M.Op("⇒"), M.VarSub("E", "1A"), M.Op("="), M.VarSub("E", "1B"), M.Op("⇒"), M.VarSub("Φ", "A"), M.Op("="), M.VarSub("Φ", "B"), M.Op("⇒"), M.Var("M"), M.Op("="), M.Txt("0"))
            ), "(4.10) [1]", true);
            b.AddPara("Ngược lại, khi rôto quay theo chiều thuận (0 < ~s~ < 1), ta có ~r~'_{2}/(2 − ~s~) < ~r~'_{2}/~s~ nên tổng trở nhánh nghịch nhỏ hơn nhiều tổng trở nhánh thuận, dẫn tới sức điện động và từ thông thuận lớn hơn hẳn nhánh nghịch, chuyển hóa từ trường tổng từ đập mạch sang từ trường quay hình elip kéo rôto tiếp tục quay [1, tr. 323]:", false);
            b.AddEquation(M.Stack(
                M.Cat(M.Var("s"), M.Op("<"), M.Txt("1"), M.Op("⇒"), M.Frac(M.PrimeSub("r", "2"), M.Cat(M.Txt("2"), M.Op("−"), M.Var("s"))), M.Op("<"), M.Frac(M.PrimeSub("r", "2"), M.Var("s")), M.Op("⇒"), M.Txt("|"), M.PrimeSub("Z", "2B"), M.Txt("|"), M.Op("<"), M.Txt("|"), M.PrimeSub("Z", "2A"), M.Txt("|")),
                M.Cat(M.Op("⇒"), M.VarSub("E", "1A"), M.Op(">"), M.VarSub("E", "1B"), M.Op("⇒"), M.VarSub("Φ", "A"), M.Op(">"), M.VarSub("Φ", "B"), M.Op("⇒"), M.Var("M"), M.Op(">"), M.Txt("0"))
            ), "(4.11) [1]", true);
            b.AddPara("Một đặc điểm khác biệt rõ rệt của động cơ không đồng bộ một pha so với động cơ ba pha là mômen cực đại ~M~_{max} phụ thuộc trực tiếp vào điện trở mạch rôto ~r~'_{2} [1, tr. 321]. Khi tăng điện trở rôto từ ~r~'_{2} lên 3~r~'_{2}, 5~r~'_{2} và 10~r~'_{2}, độ trượt tới hạn của nhánh thuận dịch về phía ~s~ lớn nơi mômen hãm ngược ~M~_{~B~} có trị số lớn hơn, làm mômen cực đại tổng ~M~_{max} giảm mạnh như trích nguyên bản Hình 21-3 [1, tr. 321] trên Hình 4.4. Bảng 4.1 tổng hợp đối chiếu hai chế độ biên trên mạch thay thế.", false);
            b.AddFigure("Hình 4.4:", "Ảnh hưởng của điện trở mạch rôto đối với đặc tính mômen ~M~ = ~f~(~s~) (trích nguyên bản Hình 21-3 [1, tr. 321]).", Fig(figsDir, "fig4_04_rotor_res.png"), 11.2, 12.4);

            b.AddTable("Bảng 4.1:", "Đối chiếu trạng thái điện từ trên mạch thay thế giữa lúc đứng yên (~s~ = 1) và xác lập (~s~ = 0,02 ÷ 0,05)",
                new[] { "Đại lượng mạch thay thế", "Chế độ đứng yên (~s~ = 1)", "Chế độ quay xác lập (~s~ = 0,02 ÷ 0,05)", "Ý nghĩa vật lý [1, tr. 320–323]" },
                new[] {
                    new[] { "Điện trở rôto nhánh thuận ~r~'_{2}/~s~", "Bằng ~r~'_{2}", "Rất lớn (20 ÷ 50 lần ~r~'_{2})", "Nhánh thuận hấp thụ phần lớn công suất điện từ." },
                    new[] { "Điện trở rôto nhánh nghịch ~r~'_{2}/(2 − ~s~)", "Bằng ~r~'_{2}", "Rất nhỏ (≈ 0,51 ~r~'_{2})", "Nhánh nghịch gần như ngắn mạch, sụt áp ~E~_{1~B~} nhỏ." },
                    new[] { "So sánh tổng trở |~Z~'_{2~A~}| và |~Z~'_{2~B~}|", "|~Z~'_{2~A~}| = |~Z~'_{2~B~}|", "|~Z~'_{2~A~}| > |~Z~'_{2~B~}|", "Điện áp nguồn ~U~_{1} đặt chủ yếu lên nhánh thuận (A)." },
                    new[] { "Từ thông khe hở ~Φ~_{~A~} và ~Φ~_{~B~}", "~Φ~_{~A~} = ~Φ~_{~B~}", "~Φ~_{~A~} > ~Φ~_{~B~}", "Từ trường chuyển từ đập mạch sang quay hình elip." },
                    new[] { "Tần số dòng rôto ~f~_{2~A~} và ~f~_{2~B~}", "~f~_{2~A~} = ~f~_{2~B~} = ~f~_{1}", "~f~_{2~A~} = ~sf~_{1}; ~f~_{2~B~} = (2 − ~s~)~f~_{1}", "Nhánh nghịch sinh dòng tần số gần 2~f~_{1} gây tổn hao phụ." },
                    new[] { "Mômen tổng ~M~ = ~M~_{~A~} − ~M~_{~B~}", "~M~ = 0 (không tự mở máy)", "~M~ = ~M~_{~A~} − ~M~_{~B~} > 0", "Xác lập tự duy trì quay chỉ với dây quấn chính." }
                },
                new[] { 2050, 1750, 2350, 2637 }, "Nguồn: Tổng hợp trực tiếp từ mạch điện thay thế Hình 21-4 và [1, tr. 320–323].", true, 10.5);

            b.AddH2("4.3. Quan hệ năng lượng, tổn hao và hiệu suất của động cơ một pha");
            b.AddH3("4.3.1. Công suất điện từ và tổn hao đồng rôto hai nhánh thuận – ngược");
            b.AddPara("Áp dụng định luật bảo toàn năng lượng của máy điện không đồng bộ [1, tr. 242–247] cho mạch điện thay thế Hình 4.1, công suất điện tác dụng ~P~_{1} nhận từ lưới sau khi trừ tổn hao đồng dây quấn Stato ~p~_{Cu1} và tổn hao sắt từ lõi thép Stato ~p~_{Fe} sẽ truyền qua khe hở không khí sang mạch rôto dưới dạng công suất điện từ của hai nhánh thuận và nghịch [1, tr. 243, 323]:");
            b.AddEquation(M.Cat(M.VarSub("P", "đt,A", true), M.Op("="), M.PrimeSubSq("I", "2A"), M.Frac(M.PrimeSub("r", "2"), M.Var("s")), M.Txt("  ;   "), M.VarSub("P", "đt,B", true), M.Op("="), M.PrimeSubSq("I", "2B"), M.Frac(M.PrimeSub("r", "2"), M.Cat(M.Txt("2"), M.Op("−"), M.Var("s"))), M.Txt("  ;   "), M.VarSub("P", "đt", true), M.Op("="), M.VarSub("P", "đt,A", true), M.Op("+"), M.VarSub("P", "đt,B", true)), "(4.12) [1]", true);
            b.AddPara("Theo quan hệ giữa tổn hao đồng rôto và công suất điện từ trong [1, tr. 247, CT (16-35)], tổn hao đồng trong mạch rôto ứng với nhánh thuận (hệ số trượt ~s~) và nhánh nghịch (hệ số trượt 2 − ~s~) lần lượt bằng:", false);
            b.AddEquation(M.Cat(M.VarSub("p", "Cu2,A", true), M.Op("="), M.Var("s"), M.VarSub("P", "đt,A", true), M.Op("="), M.PrimeSubSq("I", "2A"), M.PrimeSub("r", "2"), M.Txt("   ;    "), M.VarSub("p", "Cu2,B", true), M.Op("="), M.Paren(M.Cat(M.Txt("2"), M.Op("−"), M.Var("s"))), M.VarSub("P", "đt,B", true), M.Op("="), M.PrimeSubSq("I", "2B"), M.PrimeSub("r", "2")), "(4.13) [1]", true);
            b.AddPara("Công suất cơ toàn phần sinh ra trên trục rôto bằng hiệu giữa công suất điện từ và tổn hao đồng rôto của cả hai nhánh [1, tr. 243, CT (16-24), tr. 323]:", false);
            b.AddEquation(M.Cat(M.VarSub("P", "cơ", true), M.Op("="), M.Paren(M.Cat(M.VarSub("P", "đt,A", true), M.Op("−"), M.VarSub("p", "Cu2,A", true))), M.Op("+"), M.Paren(M.Cat(M.VarSub("P", "đt,B", true), M.Op("−"), M.VarSub("p", "Cu2,B", true))), M.Op("="), M.Paren(M.Cat(M.Txt("1"), M.Op("−"), M.Var("s"))), M.Paren(M.Cat(M.VarSub("P", "đt,A", true), M.Op("−"), M.VarSub("P", "đt,B", true)))), "(4.14) [1]", true);
            b.AddPara("Hệ thức (4.13) và (4.14) chứng minh rõ bản chất hãm của từ trường quay ngược: vì 2 − ~s~ > 1 nên tổn hao đồng rôto nhánh nghịch ~p~_{Cu2,B} = (2 − ~s~)~P~_{đt,B} lớn hơn chính công suất điện từ nhánh nghịch ~P~_{đt,B}. Như vậy, nhánh từ trường ngược làm việc ở chế độ hãm điện từ, vừa hấp thụ điện năng từ lưới vừa hút ngược cơ năng từ trục rôto để biến thành nhiệt đốt nóng mạch rôto [1, tr. 243, 320].", false);

            b.AddH3("4.3.2. Công suất đầu trục, hiệu suất và giản đồ năng lượng");
            b.AddPara("Sau khi trừ tiếp tổn hao cơ (ma sát ổ trục, quạt gió) ~p~_{cơ} và tổn hao phụ ~p~_{f}, ta thu được công suất cơ hữu ích đưa ra đầu trục ~P~_{2} và hiệu suất toàn phần ~η~ của động cơ theo [1, tr. 243, CT (16-25), (16-26)]:");
            b.AddEquation(M.Cat(M.VarSub("P", "2"), M.Op("="), M.VarSub("P", "cơ", true), M.Op("−"), M.Paren(M.Cat(M.VarSub("p", "cơ", true), M.Op("+"), M.VarSub("p", "f"))), M.Txt("   ;    "), M.Var("η"), M.Op("="), M.Frac(M.VarSub("P", "2"), M.VarSub("P", "1")), M.Op("="), M.Txt("1"), M.Op("−"), M.Frac(M.Cat(M.Txt("Σ"), M.Var("p")), M.VarSub("P", "1"))), "(4.15) [1]", true);
            b.AddPara("Giản đồ năng lượng biểu diễn dòng luân chuyển công suất và các thành phần tổn hao của máy điện không đồng bộ ở cả ba chế độ làm việc (động cơ điện, máy phát điện và hãm điện từ) được trích nguyên bản từ Hình 16-7 [1, tr. 243] trên Hình 4.5. Trong động cơ không đồng bộ một pha, nhánh thuận vận hành theo giản đồ chế độ động cơ (Hình 4.5a) trong khi nhánh nghịch vận hành theo giản đồ chế độ hãm điện từ (Hình 4.5c), giải thích trực quan nguyên nhân khiến hiệu suất của động cơ một pha luôn thấp hơn động cơ ba pha cùng cỡ.", false);
            b.AddFigure("Hình 4.5:", "Giản đồ năng lượng của máy điện không đồng bộ ở các chế độ: a) động cơ điện; b) máy phát điện; c) hãm điện từ (trích nguyên bản Hình 16-7 [1, tr. 243]).", Fig(figsDir, "fig4_05_energy_flow.png"), 15.2, 9.6);

            // =========================================================================
            // CHƯƠNG 5. ỨNG DỤNG THỰC TIỄN VÀ MỞ RỘNG SANG ĐỘNG CƠ CHẤP HÀNH KĐB HAI PHA
            // =========================================================================
            b.AddChapter("CHƯƠNG 5. ỨNG DỤNG THỰC TIỄN VÀ MỞ RỘNG SANG ĐỘNG CƠ CHẤP HÀNH KHÔNG ĐỒNG BỘ HAI PHA");

            b.AddH2("5.1. Ứng dụng động cơ một pha và chuyển đổi động cơ ba pha sang lưới một pha");
            b.AddH3("5.1.1. Phạm vi ứng dụng thực tiễn của động cơ không đồng bộ một pha");
            b.AddPara("Theo các giáo trình [1, tr. 230–231, 319, 324–325] và [2, tr. 21–23], động cơ không đồng bộ một pha công suất từ vài oát đến vài trăm oát được sử dụng rộng rãi trong đời sống sinh hoạt hằng ngày và các thiết bị công nghiệp nhẹ không có nguồn ba pha, điển hình như quạt gió, máy quay đĩa, động cơ trong tủ lạnh, máy bơm nước cỡ nhỏ và các dụng cụ công suất nhỏ. Việc lựa chọn cấu hình mở máy trong năm phương pháp tiêu chuẩn căn cứ trực tiếp vào yêu cầu mômen mở máy của phụ tải, hiệu suất – hệ số công suất lúc làm việc và mức độ đơn giản về kết cấu, như tổng hợp trong Bảng 5.1.");

            b.AddTable("Bảng 5.1:", "Định hướng lựa chọn cấu hình động cơ không đồng bộ một pha theo yêu cầu phụ tải",
                new[] { "Yêu cầu đặc trưng của phụ tải", "Cấu hình IM 1 pha phù hợp", "Cơ sở kỹ thuật từ giáo trình [1], [2]" },
                new[] {
                    new[] { "Công suất rất nhỏ, mômen mở máy rất nhỏ, không cần đảo chiều, ưu tiên kết cấu đơn giản nhất.", "Động cơ có vòng ngắn mạch (~F~)", "Không dây quấn phụ, không tụ, không CTLT; ~M~_{kđ} ≈ 35 ÷ 40% ~M~_{đm} [1, tr. 325], [2, tr. 23]." },
                    new[] { "Mômen cản lúc khởi động nhỏ (như quạt gió), yêu cầu chạy ổn định, ~η~ và cos~φ~ cao, bỏ CTLT.", "Động cơ tụ điện làm việc (~C~_{lv})", "Tụ ~C~_{lv} nối thường trực tạo từ trường gần tròn ở chế độ định mức; ~M~_{kđ} ≈ 55 ÷ 60% ~M~_{đm} [1, tr. 324], [2, tr. 22]." },
                    new[] { "Mômen mở máy mức trung bình, cần kết cấu đơn giản không dùng tụ điện.", "Động cơ điện trở mở máy (~R~_{k})", "Dây quấn phụ có điện trở lớn + CTLT cắt ở 75 ÷ 80% ~n~_{1}; ~M~_{kđ} ≈ 150 ÷ 170% ~M~_{đm} [1, tr. 324], [2, tr. 21]." },
                    new[] { "Phụ tải đòi hỏi mômen mở máy rất lớn (như máy nén tủ lạnh, tải khởi động nặng).", "Động cơ tụ mở máy (~C~_{k}) hoặc tụ kép (~C~_{k} // ~C~_{lv})", "Tụ ~C~_{k} cho ~M~_{kđ} ≈ 340 ÷ 350% ~M~_{đm}; loại tụ kép đạt đồng thời ~M~_{kđ} lớn (≈ 190 ÷ 200% ~M~_{đm}) và ~η~, cos~φ~ xác lập cao [1, tr. 324], [2, tr. 21–22]." }
                },
                new[] { 2750, 2150, 3887 }, "Nguồn: Tổng hợp trực tiếp từ [1, tr. 230–231, 319, 324–325] và [2, tr. 21–23].", true, 10.5);

            b.AddH3("5.1.2. Chuyển đổi động cơ không đồng bộ ba pha sang làm việc trên lưới một pha");
            b.AddPara("Trong một số trường hợp thực tế cần sử dụng động cơ không đồng bộ ba pha sẵn có trên nguồn lưới điện xoay chiều một pha, giáo trình [1, tr. 325–326, Hình 21-9] trình bày phương án đặt điện áp một pha vào hai dây quấn pha nối với nhau (theo kiểu đấu Sao Y hoặc Tam giác Δ), còn dây quấn pha thứ ba được nối thêm điện dung làm việc/mở máy (hoặc điện trở mở máy ~R~_{k}) đóng vai trò dây quấn phụ để mở máy và tăng cường mômen khi làm việc, như trích nguyên bản trên Hình 5.1.");
            b.AddFigure("Hình 5.1:", "Các sơ đồ đấu nối vận hành động cơ KĐB ba pha trên lưới điện một pha (trích nguyên bản Hình 21-9 [1, tr. 325]).", Fig(figsDir, "fig5_01_3ph_to_1ph.png"), 11.6, 13.6);
            b.AddPara("Tuy nhiên, kinh nghiệm vận hành và tính toán trong giáo trình [1, tr. 326] chỉ ra rằng khi đổi động cơ không đồng bộ ba pha sang làm việc như động cơ một pha kiểu điện dung thì các đặc tính làm việc của động cơ bị kém đi đáng kể trong khi chi phí bộ tụ điện dung lớn tăng cao. Vì lý do kinh tế và kỹ thuật đó, giáo trình [1, tr. 326] khuyến nghị chỉ thường chuyển đổi các động cơ không đồng bộ ba pha có công suất định mức không quá 1,7 kW sang động cơ một pha kiểu điện dung.");

            b.AddH2("5.2. Ứng dụng mở rộng sang động cơ chấp hành không đồng bộ hai pha");
            b.AddH3("5.2.1. Cấu tạo bốn dạng rôto và nguyên lý tạo mômen hai pha");
            b.AddPara("Một nhánh ứng dụng trực tiếp quan trọng của lý thuyết máy điện không đồng bộ hai pha – một pha trong lĩnh vực tự động hóa là động cơ chấp hành không đồng bộ hai pha (AC ServoMotor), có công suất chế tạo phổ biến từ 0,1 đến 300 W [3, tr. 49], [4, tr. 51]. Stato của máy ghép bằng lá thép kỹ thuật điện và bố trí hai dây quấn đặt lệch nhau một góc điện ~θ~ = 90° trong không gian: dây quấn kích thích ~W~_{kt} đặt dưới điện áp kích thích không đổi ~U~_{kt} = const và dây quấn điều khiển ~W~_{đk} đặt dưới điện áp điều khiển thay đổi được ~U~_{đk} [3, tr. 49], [4, tr. 51].");
            b.AddPara("Theo tài liệu [4, tr. 51], động cơ chấp hành không đồng bộ hai pha được phân loại theo bốn dạng kết cấu rôto: (1) rôto lồng sóc có lõi sắt và thanh dẫn đúc nhôm hoặc đồng thau có điện trở suất lớn; (2) rôto hình cốc rỗng không dẫn từ bằng nhôm hoặc duy-ra (hợp kim đồng – nhôm có điện trở suất cao) quay giữa Stato ngoài và Stato trong như trích nguyên bản Hình 3.14 [3, tr. 49] trên Hình 5.2, có tốc độ đồng bộ 1500 ÷ 30000 vòng/phút; (3) rôto rỗng dẫn từ có điện trở suất lớn không cần Stato trong; và (4) rôto khối sắt từ không răng rãnh. Về nguyên lý tạo mômen, với góc lệch không gian ~θ~ = ~π~/2 và điện áp kích thích không đổi (~I~_{kt} = const), mômen điện từ của động cơ chấp hành không đồng bộ hai pha xác định theo [4, tr. 51]:");
            b.AddEquation(M.Cat(M.Var("M"), M.Op("="), M.VarSub("M", "2pha", true), M.Op("="), M.VarSub("C", "M"), M.VarSub("I", "kt", true), M.VarSub("I", "đk", true), M.Txt("sin"), M.Var("β"), M.Txt("sin"), M.Var("θ"), M.Op("⇒"), M.Var("M"), M.Op("="), M.Var("C"), M.VarSub("I", "đk", true), M.Txt("sin"), M.Var("β")), "(5.1) [4]", true);
            b.AddPara("trong đó ~β~ là góc lệch pha thời gian giữa hai dòng điện kích thích và điều khiển (~I~_{kt}, ~I~_{đk}) [4, tr. 51].", false);
            b.AddFigure("Hình 5.2:", "Cấu tạo động cơ chấp hành không đồng bộ hai pha rôto hình cốc rỗng (trích nguyên bản Hình 3.14 [3, tr. 49]).", Fig(figsDir, "fig5_02_ac_servo_struct.png"), 15.4, 7.6);

            b.AddH3("5.2.2. Ba phương pháp điều khiển tốc độ: biên độ, pha và hỗn hợp");
            b.AddPara("Từ biểu thức mômen (5.1), tốc độ của động cơ chấp hành không đồng bộ hai pha được điều khiển bằng cách thay đổi trị số dòng điện điều khiển ~I~_{đk} (qua ~U~_{đk}), thay đổi góc pha ~β~, hoặc thay đổi đồng thời cả hai đại lượng theo ba phương pháp cơ bản trong các tài liệu [3, tr. 49] và [4, tr. 51–54]. Sử dụng hệ đơn vị tương đối với tốc độ tương đối ~ν~ = ~n~/~n~_{1}, mômen tương đối ~m~ = ~M~/~M~_{kđ0} (~M~_{kđ0} là mômen khởi động khi từ trường quay tròn), hệ số tín hiệu ~α~ = ~U~_{đk}/~U~_{kt}, tỷ số biến áp ~k~ = ~W~_{kt}/~W~_{đk} và điện áp điều khiển tương đối ~α~_{~e~} = ~αk~ [4, tr. 52], đặc tính làm việc của ba phương pháp được thiết lập như sau.");
            b.AddSubItemHeading("a) Điều khiển biên độ");
            b.AddPara("Giữ điện áp kích thích ~U~_{kt} = const và góc lệch pha ~β~ = 90° = const (nhờ bộ tạo pha), thay đổi biên độ điện áp điều khiển ~U~_{đk} (khi ~α~_{~e~} = 1 thì từ trường trong máy là từ trường quay tròn) [4, tr. 52]. Phương trình đặc tính cơ ~ν~ = ~f~(~m~) và đặc tính điều chỉnh ~ν~ = ~f~(~α~_{~e~}) có dạng [4, tr. 53]:");
            b.AddEquation(M.Cat(M.Var("ν"), M.Op("="), M.Frac(M.Cat(M.Txt("2"), M.Paren(M.Cat(M.VarSub("α", "e"), M.Op("−"), M.Var("m")))), M.Cat(M.Txt("1"), M.Op("+"), M.SubSup(M.Var("α"), M.Var("e"), M.Txt("2"))))), "(5.2) [4]", true);
            b.AddPara("Họ đặc tính nguyên bản trích từ [4, tr. 52] trên Hình 5.3 cho thấy các đường đặc tính cơ tuyến tính nhưng cắt nhau và đặc tính điều chỉnh không tuyến tính, làm giảm độ chính xác điều khiển [4, tr. 53].", false);
            b.AddFigure("Hình 5.3:", "Đặc tính cơ ~ν~ = ~f~(~m~) và đặc tính điều chỉnh ~ν~ = ~f~(~α~_{~e~}) khi điều khiển biên độ (trích nguyên bản [4, tr. 52]).", Fig(figsDir, "fig5_03_amp_ctrl_curves.png"), 15.0, 7.5);

            b.AddSubItemHeading("b) Điều khiển pha");
            b.AddPara("Giữ cố định biên độ cả hai điện áp ~U~_{kt} = const và ~U~_{đk} = const, chỉ thay đổi góc lệch pha thời gian ~β~ giữa hai pha bằng bộ dịch pha [4, tr. 53]. Phương trình đặc tính có dạng tuyến tính hoàn toàn theo sin~β~ và ~m~ [4, tr. 53]:");
            b.AddEquation(M.Cat(M.Var("ν"), M.Op("="), M.Txt("sin"), M.Var("β"), M.Op("−"), M.Var("m")), "(5.3) [4]", true);
            b.AddPara("Như thể hiện trên Hình 5.4 [4, tr. 53], cả đặc tính cơ và đặc tính điều chỉnh đều là các đường thẳng tuyến tính song song; tuy nhiên việc điều khiển bộ dịch pha tương đối phức tạp [4, tr. 53].", false);
            b.AddFigure("Hình 5.4:", "Đặc tính cơ ~ν~ = ~f~(~m~) và đặc tính điều chỉnh ~ν~ = ~f~(sin~β~) khi điều khiển pha (trích nguyên bản [4, tr. 53]).", Fig(figsDir, "fig5_04_phase_ctrl_curves.png"), 14.8, 7.5);

            b.AddSubItemHeading("c) Điều khiển hỗn hợp (biên – pha)");
            b.AddPara("Mắc thêm một tụ điện nối tiếp vào mạch kích thích sao cho điện áp kích thích ~U~_{kt} = ~U~ − ~U~_{~C~} thay đổi đồng thời cả biên độ lẫn góc pha theo tốc độ quay, kết hợp mắc điện trở điều chỉnh ~R~ ở mạch điều khiển [4, tr. 54]. Phương trình đặc tính được xác định bởi [4, tr. 54]:");
            b.AddEquation(M.Cat(M.Var("ν"), M.Op("="), M.Frac(M.Cat(M.Txt("2"), M.Paren(M.Cat(M.VarSub("α", "e"), M.Txt("sin"), M.Var("β"), M.Op("−"), M.Var("m")))), M.Cat(M.Txt("1"), M.Op("+"), M.SubSup(M.Var("α"), M.Var("e"), M.Txt("2"))))), "(5.4) [4]", true);
            b.AddPara("Họ đặc tính trích nguyên bản từ [4, tr. 54] thể hiện trên Hình 5.5 cho thấy tuy đặc tính chưa hoàn toàn tuyến tính nhưng sơ đồ rất đơn giản nên được sử dụng phổ biến trong thực tế [4, tr. 54]. Bảng 5.2 tổng hợp so sánh ba phương pháp điều khiển này.", false);
            b.AddFigure("Hình 5.5:", "Đặc tính cơ và đặc tính điều chỉnh khi điều khiển hỗn hợp biên – pha (trích nguyên bản [4, tr. 54]).", Fig(figsDir, "fig5_05_mixed_ctrl_curves.png"), 15.0, 7.5);

            b.AddTable("Bảng 5.2:", "So sánh ba phương pháp điều khiển động cơ chấp hành không đồng bộ hai pha",
                new[] { "Phương pháp điều khiển", "Đại lượng tác động và phương trình đặc tính", "Đặc điểm tuyến tính và thực tế áp dụng [4, tr. 52–54]" },
                new[] {
                    new[] { "Điều khiển biên độ", "Giữ ~U~_{kt} = const, ~β~ = 90°; đổi ~U~_{đk}. CT (5.2): ~ν~ = 2(~α~_{~e~} − ~m~)/(1 + ~α~_{~e~}^{2}).", "Đặc tính cơ tuyến tính nhưng cắt nhau; đặc tính điều chỉnh phi tuyến nên điều khiển kém chính xác." },
                    new[] { "Điều khiển pha", "Giữ ~U~_{kt} = const, ~U~_{đk} = const; đổi góc ~β~. CT (5.3): ~ν~ = sin~β~ − ~m~.", "Cả đặc tính cơ và đặc tính điều chỉnh đều tuyến tính tốt, nhưng bộ dịch pha phức tạp." },
                    new[] { "Điều khiển hỗn hợp (biên – pha)", "Mắc tụ mạch kích thích và điện trở ~R~ mạch điều khiển. CT (5.4): ~ν~ = 2(~α~_{~e~}sin~β~ − ~m~)/(1 + ~α~_{~e~}^{2}).", "Sơ đồ rất đơn giản; độ phi tuyến nhỏ chấp nhận được khi không đòi hỏi độ chính xác quá cao nên rất hay gặp trong thực tế." }
                },
                new[] { 1950, 3200, 3637 }, "Nguồn: Tổng hợp trực tiếp từ [4, tr. 51–54].", true, 10.5);

            b.AddH3("5.2.3. Hiện tượng tự quay, hai nhóm nguyên nhân và biện pháp khắc phục");
            b.AddPara("Một yêu cầu bắt buộc đối với động cơ chấp hành không đồng bộ hai pha là khi cắt tín hiệu điều khiển (~U~_{đk} = 0), rôto phải dừng hẳn chứ không được tiếp tục quay (hiện tượng tự quay) [3, tr. 50], [4, tr. 54–56]. Tài liệu [4, tr. 54–56] chỉ rõ hiện tượng tự quay phát sinh từ hai nhóm nguyên nhân hoàn toàn khác nhau.");
            b.AddSubItemHeading("a) Nguyên nhân do nguyên lý làm việc (thông số điện trở rôto)");
            b.AddPara("Khi cắt tín hiệu điều khiển (~U~_{đk} = 0) trong khi cuộn kích thích vẫn nối lưới (~U~_{kt} ≠ 0), động cơ chấp hành hai pha lập tức biến thành động cơ không đồng bộ một pha với từ trường đập mạch (~M~_{2pha} chuyển sang ~M~_{1pha}) [4, tr. 55]. Ở động cơ không đồng bộ bình thường có điện trở rôto nhỏ nên hệ số trượt tới hạn nhỏ (~s~_{m} = 0,2 ÷ 0,3 < 1), tại điểm làm việc ~s~_{~A~} mômen tổng một pha vẫn dương (~M~_{1pha} > 0) khiến rôto tiếp tục quay theo quán tính [3, tr. 50], [4, tr. 55]. Để triệt tiêu hiện tượng tự quay, cần chế tạo rôto có điện trở lớn (rôto cốc rỗng điện trở suất cao) sao cho hệ số trượt tới hạn thỏa mãn điều kiện chống tự quay (thực tế chế tạo ~s~_{m} = 2 ÷ 4 theo [4, tr. 56] hoặc ~s~_{m} = 3 ÷ 4 theo [3, tr. 50]):");
            b.AddEquation(M.Cat(M.VarSub("s", "m"), M.Op("="), M.Frac(M.PrimeSub("r", "2"), M.Cat(M.VarSub("x", "1"), M.Op("+"), M.PrimeSub("x", "2"))), M.Op("≥"), M.Txt("1"), M.Txt("    (thực tế:  "), M.VarSub("s", "m"), M.Op("="), M.Txt("2 ÷ 4  hoặc  3 ÷ 4)")), "(5.5) [3], [4]", true);
            b.AddPara("Khi thỏa mãn (5.5), đường cong mômen tổng một pha ~M~_{1pha} nằm hoàn toàn trong vùng mômen hãm âm (~M~_{1pha} < 0 trên toàn khoảng 0 < ~s~ < 1), ngược chiều với quán tính quay làm động cơ dừng lại ngay lập tức khi cắt ~U~_{đk}, đồng thời tuyến tính hóa đặc tính cơ [3, tr. 50], [4, tr. 55–56]. Cơ chế dịch chuyển đường cong mômen khi tăng ~s~_{m} từ 0,5 lên 1 theo [4, tr. 55] và đặc tính chống tự quay ứng với ~s~_{m} = 3 ÷ 4 theo Hình 3.15 [3, tr. 50] được thể hiện rõ nét trên Hình 5.6 và Hình 5.7. Nhược điểm đánh đổi của kết cấu rôto rỗng là khe hở không khí lớn (~δ~ = 0,3 ÷ 1,4 mm) làm dòng từ hóa ~I~_{0} lớn, hệ số công suất cos~φ~ và hiệu suất thấp, trọng lượng máy lớn hơn [3, tr. 50].", false);
            b.AddFigure("Hình 5.6:", "Phân tích hiện tượng tự quay và khắc phục bằng tăng độ trượt tới hạn ~s~_{m} từ 0,5 lên 1 (trích nguyên bản [4, tr. 55]).", Fig(figsDir, "fig5_06_selfrun_ee4205.png"), 10.6, 14.5);
            b.AddFigure("Hình 5.7:", "Đặc tính cơ chống tự quay ứng với ~s~_{m} = 3 ÷ 4 của động cơ chấp hành KĐB hai pha (trích nguyên bản Hình 3.15 [3, tr. 50]).", Fig(figsDir, "fig5_07_ac_servo_curve.png"), 14.2, 12.0);

            b.AddSubItemHeading("b) Nguyên nhân do công nghệ chế tạo");
            b.AddPara("Ngoài nguyên nhân về thông số điện từ, tài liệu [4, tr. 56] còn chỉ ra trường hợp rôto vẫn tự quay ngay khi mới đóng ~U~_{kt} ≠ 0 dù chưa hề cấp ~U~_{đk} do bốn sai sót công nghệ chế tạo: (1) một số lá thép Stato cách điện không tốt tạo ngắn mạch về từ làm tăng dòng Foucault cục bộ có bản chất vật lý giống động cơ vòng ngắn mạch; (2) một vài vòng dây của dây quấn Stato bị ngắn mạch; (3) hai cuộn dây kích thích và điều khiển đặt lệch nhau góc khác 90°; và (4) khe hở không khí không đều hoặc thành rôto rỗng có độ dày không đều. Tất cả các lỗi này biến từ trường đập mạch thành từ trường quay elip sinh mômen khởi động khác không; biện pháp khắc phục là nâng cao tay nghề, chế tạo chính xác và cải tiến quy trình công nghệ [4, tr. 56]. Khi bảo đảm tốt các điều kiện trên, động cơ chấp hành không đồng bộ hai pha được ứng dụng rộng rãi trong rô bốt, băng tải – băng chuyền, cơ cấu lấy nét tự động máy ảnh, hệ thống theo dõi năng lượng mặt trời, định vị ăng-ten, máy cắt – tạo hình kim loại, chế biến gỗ/CNC và dệt may [4, tr. 56].");

            // =========================================================================
            // KẾT LUẬN VÀ KIẾN NGHỊ (100% grounded in [1]-[4], zero fabrication)
            // =========================================================================
            b.AddChapter("KẾT LUẬN VÀ KIẾN NGHỊ");

            b.AddPara("Bài tiểu luận “Nghiên cứu chi tiết động cơ không đồng bộ một pha” đã hệ thống hóa một cách khoa học, đồng nhất và đối chiếu trực tiếp từng công thức, hình vẽ với bốn tài liệu giáo trình chuẩn [1]–[4] toàn bộ các nội dung trọng tâm từ cấu tạo, nguyên lý điện từ, phương pháp mở máy – đảo chiều – điều chỉnh tốc độ, mô hình toán học, quan hệ năng lượng cho đến ứng dụng thực tiễn và sự mở rộng sang động cơ chấp hành không đồng bộ hai pha. Toàn bộ 41 hình ảnh minh họa đơn lẻ kích thước lớn và 35 phương trình toán học trong tiểu luận đều trích nguyên bản và gắn mã trích dẫn trực tiếp tới danh mục tài liệu tham khảo.");
            b.AddPara("Về cấu tạo và lý thuyết từ trường quay, động cơ không đồng bộ một pha công suất từ vài oát đến vài trăm oát có lõi sắt ghép từ lá thép kỹ thuật điện dày 0,5 mm, rôto lồng sóc (làm rãnh chéo một bước răng ở máy công suất nhỏ), khe hở không khí đều rất nhỏ (~δ~ = 0,2 ÷ 1 mm), hai dây quấn chính – phụ đặt lệch nhau 90° điện (sơ đồ 24 rãnh bố trí 16/24 rãnh cho cuộn chính và 8/24 rãnh cho cuộn phụ) kết hợp phần tử phụ trợ mở máy và bộ ngắt ly tâm cắt ở 75 ÷ 80% ~n~_{1}, hoặc kết cấu cực lồi có vòng ngắn mạch ~F~ ôm khoảng 1/3 cực từ. Theo thuyết hai từ trường quay (2.3), từ trường đập mạch một pha tương đương hai từ trường quay ngược chiều nhau làm mômen khởi động triệt tiêu tại ~s~ = 1; hệ phương trình (2.7)–(2.9) khẳng định tụ điện (~x~_{~C~} < 0) là giải pháp tối ưu để tiến tới từ trường quay tròn lý tưởng.");
            b.AddPara("Về đặc tính mở máy, mô hình toán học và mở rộng ứng dụng, trong năm phương pháp mở máy tiêu chuẩn, loại tụ điện khởi động cho mômen mở máy lớn nhất (≈ 340 ÷ 350% ~M~_{đm}), loại tụ làm việc đạt độ tin cậy cao nhờ bỏ bộ ngắt ly tâm, còn loại tụ kép dung hòa tốt nhất cả mômen mở máy và hiệu suất – hệ số công suất xác lập. Mạch điện thay thế hai nhánh thuận – nghịch (Hình 4.1) cùng hệ phương trình (4.1)–(4.15) chứng minh rõ nguyên nhân làm giảm ~M~_{max} khi tăng điện trở rôto ~r~'_{2} (Hình 4.4) và cơ chế hãm điện từ gây tổn hao phụ của nhánh nghịch (~p~_{Cu2,B} = (2 − ~s~)~P~_{đt,B}). Mở rộng sang Chương 5 làm rõ giới hạn chuyển đổi động cơ ba pha sang lưới một pha kiểu điện dung (không quá 1,7 kW) và hệ thống hóa đầy đủ ba phương pháp điều khiển biên độ, pha, hỗn hợp cùng điều kiện chống tự quay ~s~_{m} ≥ 1 (thực tế ~s~_{m} = 2 ÷ 4 [4] hoặc 3 ÷ 4 [3]) của động cơ chấp hành không đồng bộ hai pha.");
            b.AddPara("Từ kết quả phân tích của tiểu luận, các kiến nghị kỹ thuật được rút ra bám sát khuyến cáo của các giáo trình gốc gồm: lựa chọn đúng cấu hình mở máy trong năm phương pháp theo đặc tính mômen cản khởi động của phụ tải; chỉ áp dụng phương pháp điều chỉnh tốc độ bằng giảm điện áp Stato cho nhóm tải có mômen giảm theo tốc độ như quạt gió vì dải chỉnh cho tải mômen không đổi chỉ đạt khoảng 15% [1, tr. 297]; tuân thủ giới hạn công suất không vượt quá 1,7 kW khi đổi động cơ ba pha sang một pha kiểu điện dung [1, tr. 326]; và trong chế tạo động cơ chấp hành không đồng bộ hai pha cần bảo đảm đồng thời điều kiện thông số điện trở rôto (~s~_{m} ≥ 1, thực tế 2 ÷ 4 [4] hoặc 3 ÷ 4 [3]) lẫn độ chính xác công nghệ cách điện lá thép, góc đặt dây quấn 90° và độ đồng đều khe hở không khí nhằm loại bỏ triệt để hiện tượng tự quay [3, tr. 50], [4, tr. 56].");

            // =========================================================================
            // TÀI LIỆU THAM KHẢO (100% verified from user's 4 reference PDFs)
            // =========================================================================
            b.AddChapter("TÀI LIỆU THAM KHẢO");

            b.AddRefItem("[1]", "Vũ Gia Hanh (Chủ biên), Trần Khánh Hà, Phan Tử Thụ và Nguyễn Văn Sáu, *Máy điện — Tập 1* (In lần thứ 6, có sửa chữa và bổ sung), Nhà xuất bản Khoa học và Kỹ thuật, Hà Nội, 2006.");
            b.AddRefItem("[2]", "Trần Vĩnh Thái, *Bài giảng Máy điện trong điều khiển tự động*, Bộ môn Thiết bị điện – Điện tử, Trường Đại học Bách khoa Hà Nội, Hà Nội, 2008.");
            b.AddRefItem("[3]", "Nguyễn Trọng Thắng, *Giáo trình Máy điện đặc biệt*, Bộ môn Cơ sở Kỹ thuật điện, Khoa Điện, Trường Đại học Sư phạm Kỹ thuật Thành phố Hồ Chí Minh, Thành phố Hồ Chí Minh, 2006.");
            b.AddRefItem("[4]", "Trường Đại học Bách khoa Hà Nội, *Giáo trình EE4205 — Máy điện trong thiết bị tự động và điều khiển* (Tài liệu học phần lưu hành nội bộ), Hà Nội.");
        }

        public static HaUIDocxBuilder BuildAll(string figsDir, string docxPath, string htmlPath, Dictionary<string, string> pageMap = null)
        {
            var b = new HaUIDocxBuilder(pageMap);
            BuildCoverAndFrontMatter(b, figsDir);
            BuildIntroductionAndChapters1To2(b, figsDir);
            BuildChapters3To5AndBackMatter(b, figsDir);
            b.Save(docxPath, htmlPath);
            return b;
        }
    }
}
