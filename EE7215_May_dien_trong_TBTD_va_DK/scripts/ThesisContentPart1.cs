using System;
using System.IO;

namespace HaUIThesis
{
    public static partial class ThesisBuilder
    {
        static string Fig(string figsDir, string name) { return Path.Combine(figsDir, name); }

        static void BuildCoverAndFrontMatter(HaUIDocxBuilder b)
        {
            // ========== SECTION 1: COVER & INNER COVER (No page numbers) ==========
            b.StartCoverSection();
            b.CoverPage(false); // Outer Cover (Bìa chính)
            b.CoverPage(true);  // Inner Cover (Phụ bìa)
            b.EndCoverStartFrontMatter();

            // ========== SECTION 2: FRONT MATTER (Lower Roman i, ii, iii...) ==========
            // 1. LỜI CAM ĐOAN (starts immediately on page i after section break — no pageBreakBefore!)
            b.AddFrontTitle("LỜI CAM ĐOAN", false, true);
            b.AddPara("Nhóm học viên thực hiện gồm Nghiêm Đức Bình và Nguyễn Phi Hùng (Nhóm 5), học viên chương trình đào tạo trình độ Thạc sĩ ngành Kỹ thuật điện (mã ngành 8520201), Trường Đại học Công nghiệp Hà Nội, xin cam đoan rằng tiểu luận học phần **“Nghiên cứu chi tiết Động cơ không đồng bộ một pha (Single-Phase Induction Motor — IM 1 pha)”** thuộc học phần *Máy điện trong thiết bị tự động và điều khiển (EE7215)* là công trình học thuật do nhóm trực tiếp tổng hợp, phân tích, hệ thống hóa và trình bày dưới sự hướng dẫn khoa học của **TS. Phí Hoàng Nhã**.");
            b.AddPara("Toàn bộ cơ sở lý thuyết, công thức toán học, số liệu kỹ thuật, đặc tính làm việc và sơ đồ minh họa trong tiểu luận đều được đối chiếu trung thực và trích dẫn đầy đủ từ các giáo trình, bài giảng chuyên ngành trong danh mục tài liệu tham khảo [1]–[4]. Nhóm học viên hoàn toàn chịu trách nhiệm trước Bộ môn, Khoa và Nhà trường về tính trung thực và tính chuẩn xác khoa học của nội dung tiểu luận này.");
            b.AddPara("*Hà Nội, ngày ...... tháng ...... năm 2026*", false, false, "right", 60);
            b.AddPara("**ĐẠI DIỆN NHÓM HỌC VIÊN THỰC HIỆN**", false, false, "right", 40);
            b.AddPara("*(Ký và ghi rõ họ tên)*", false, false, "right", 960);
            b.AddPara("**Nghiêm Đức Bình   —   Nguyễn Phi Hùng**", false, false, "right", 120);

            // 2. LỜI CẢM ƠN
            b.AddFrontTitle("LỜI CẢM ƠN", true, true);
            b.AddPara("Trong quá trình học tập học phần *Máy điện trong thiết bị tự động và điều khiển (EE7215)* thuộc chương trình đào tạo trình độ Thạc sĩ ngành Kỹ thuật điện tại Trường Đại học Công nghiệp Hà Nội, nhóm học viên đã nhận được sự giảng dạy tận tâm, những định hướng chuyên môn sâu sắc và sự hỗ trợ quý báu từ quý Thầy, Cô.");
            b.AddPara("Trước hết, nhóm học viên xin bày tỏ lòng biết ơn chân thành và sâu sắc nhất tới **TS. Phí Hoàng Nhã** — Giảng viên hướng dẫn học phần, người đã trực tiếp truyền đạt những kiến thức nền tảng và chuyên sâu về máy điện trong hệ thống tự động hóa, đồng thời gợi mở phương pháp tiếp cận hệ thống trong việc phân tích cấu tạo, mô hình hóa toán học và đối chiếu đa chiều giữa các loại động cơ điện hiện đại.");
            b.AddPara("Nhóm học viên cũng xin gửi lời cảm ơn tới Ban Giám hiệu Trường Đại học Công nghiệp Hà Nội, lãnh đạo Khoa Điện (Trường Điện – Điện tử) cùng toàn thể các Thầy, Cô giáo và các anh chị học viên lớp Cao học ngành Kỹ thuật điện đã luôn đồng hành, trao đổi học thuật và tạo điều kiện thuận lợi trong suốt quá trình nghiên cứu.");
            b.AddPara("Mặc dù nhóm đã hết sức cố gắng đối chiếu chặt chẽ với các giáo trình kinh điển và hoàn thiện tỉ mỉ về cả nội dung lẫn hình thức trình bày, song tiểu luận khó tránh khỏi những hạn chế nhất định. Nhóm học viên rất mong nhận được những ý kiến đóng góp quý báu từ quý Thầy, Cô và bạn đọc để tiếp tục nâng cao chất lượng nghiên cứu trong thời gian tới.");
            b.AddPara("Xin trân trọng cảm ơn!", true, false, "both", 160);
            b.AddPara("*Hà Nội, năm 2026*", false, false, "right", 40);
            b.AddPara("**Nhóm học viên thực hiện (Nhóm 5)**", false, false, "right", 120);

            // 2b. TÓM TẮT TIỂU LUẬN & ABSTRACT (1 trang song ngữ súc tích chuẩn Thạc sĩ HaUI)
            b.AddFrontTitle("TÓM TẮT TIỂU LUẬN", true, true);
            b.AddPara("Động cơ không đồng bộ một pha (IM 1 pha) là loại máy điện động lực công suất nhỏ phổ biến nhất trong dân dụng, thương mại và thiết bị phụ trợ nhờ đấu trực tiếp lưới xoay chiều một pha 220 V – 50 Hz, rôto lồng sóc bền bỉ và giá thành thấp. Trên cơ sở đối chiếu chặt chẽ với bốn tài liệu học thuật chuẩn [1]–[4], tiểu luận hệ thống hóa cấu tạo chi tiết, nguyên lý điện từ theo thuyết hai từ trường quay, năm phương pháp mở máy đặc trưng, phương pháp điều chỉnh tốc độ, mô hình mạch thay thế hai nhánh thuận – ngược, ảnh hưởng điện trở rôto ~r~'_{2}, giản đồ năng lượng, điều kiện chống tự quay (~s~_{m} = 3 ÷ 4) của động cơ chấp hành KĐB hai pha, đồng thời xây dựng sơ đồ giải phẫu mã hóa màu so sánh toàn diện cấu tạo tám loại động cơ chính trong hệ thống tự động và điều khiển.", true, false, "both", 80);
            b.AddPara("**Từ khóa:** Động cơ không đồng bộ một pha; Thuyết hai từ trường quay; Mạch điện thay thế; Phương pháp mở máy; So sánh cấu tạo tám động cơ điện.", false, false, "both", 160);

            b.AddPara("**ABSTRACT**", false, true, "center", 80);
            b.AddPara("*The single-phase induction motor (IM 1-phase) is the most ubiquitous fractional-horsepower electric actuator across residential, commercial, and auxiliary automation applications owing to direct 220 V – 50 Hz single-phase operation, rugged squirrel-cage rotor construction, and low cost. Grounded rigorously in four standard electrical machine references [1]–[4], this Master's essay systematically investigates the asymmetrical two-phase stator construction, double revolving-field theory, five starting topologies, speed control laws, forward–backward equivalent-circuit modeling, rotor-resistance impact on peak torque, dual-branch energy balance, and the anti-self-running criterion (~s~_{m} = 3 ÷ 4) for two-phase AC servomotors, alongside a color-coded anatomical comparison of all eight primary electric motors in automatic control systems.*", true, false, "both", 80);
            b.AddPara("**Keywords:** *Single-phase induction motor; Double revolving-field theory; Equivalent circuit; Starting methods; Structural comparison of eight electric motors.*", false, false, "both", 80);

            // 3. MỤC LỤC
            b.AddFrontTitle("MỤC LỤC", true, false);
            b.InsertTocPlaceholder();

            // 4. DANH MỤC KÝ HIỆU VÀ CHỮ VIẾT TẮT
            b.AddFrontTitle("DANH MỤC KÝ HIỆU VÀ CHỮ VIẾT TẮT", true, true);
            b.AddPara("**1. Danh mục chữ viết tắt**", false, true, "left", 80);
            b.AddTable("", "",
                new[] { "Chữ viết tắt", "Thuật ngữ đầy đủ (Tiếng Anh / Tiếng Việt)" },
                new[] {
                    new[] { "**AC**", "Alternating Current — Dòng điện xoay chiều" },
                    new[] { "**BLDC**", "Brushless Direct Current Motor — Động cơ một chiều không chổi than" },
                    new[] { "**CS**", "Capacitor Start — Động cơ tụ điện khởi động" },
                    new[] { "**CSR**", "Capacitor Start – Capacitor Run — Động cơ tụ điện kép (tụ khởi động và tụ làm việc)" },
                    new[] { "**CTLT**", "Công tắc ly tâm (bộ ngắt mạch phụ theo tốc độ)" },
                    new[] { "**DC**", "Direct Current — Dòng điện một chiều" },
                    new[] { "**DD**", "Direct Drive — Động cơ truyền động trực tiếp (giảm tốc không hộp số)" },
                    new[] { "**ĐC / ĐKTĐ**", "Động cơ / Điều khiển tự động" },
                    new[] { "**FOC**", "Field-Oriented Control — Điều khiển tựa theo từ thông rôto (điều khiển vectơ)" },
                    new[] { "**IM**", "Induction Motor — Động cơ không đồng bộ (động cơ cảm ứng)" },
                    new[] { "**IPM / SPM**", "Interior / Surface Permanent Magnet — Nam châm vĩnh cửu đặt chìm / gắn bề mặt" },
                    new[] { "**KĐB**", "Không đồng bộ" },
                    new[] { "**KTĐ**", "Kỹ thuật điện (lá thép kỹ thuật điện)" },
                    new[] { "**LSRM**", "Linear Switched Reluctance Motor — Động cơ từ trở chuyển mạch tuyến tính" },
                    new[] { "**NCVC**", "Nam châm vĩnh cửu" },
                    new[] { "**PMSM**", "Permanent Magnet Synchronous Motor — Động cơ đồng bộ nam châm vĩnh cửu" },
                    new[] { "**PSC**", "Permanent Split Capacitor — Động cơ tụ điện thường trực" },
                    new[] { "**Sđđ / STĐ**", "Sức điện động / Sức từ động" },
                    new[] { "**SRM**", "Switched Reluctance Motor — Động cơ từ trở chuyển mạch" }
                },
                new[] { 2000, 6788 }, null, false, 11);

            b.PageBreak();
            b.AddPara("**2. Danh mục ký hiệu toán học và đại lượng vật lý**", false, true, "left", 80);
            b.AddTable("", "",
                new[] { "Ký hiệu", "Ý nghĩa đại lượng vật lý", "Đơn vị" },
                new[] {
                    new[] { "~f~_{1}, ~f~_{2}", "Tần số lưới điện Stato và tần số dòng điện cảm ứng rôto", "Hz" },
                    new[] { "~f~_{2~A~}, ~f~_{2~B~}", "Tần số dòng điện rôto ứng với từ trường quay thuận và quay ngược", "Hz" },
                    new[] { "~n~_{1}, ~n~, ~n~_{đm}", "Tốc độ đồng bộ của từ trường quay, tốc độ rôto và tốc độ định mức", "vòng/phút" },
                    new[] { "~ω~_{1}, ~ω~", "Tốc độ góc đồng bộ (~ω~_{1} = 2~πf~_{1}/~p~) và tốc độ góc cơ của rôto", "rad/s" },
                    new[] { "~p~, 2~p~", "Số đôi cực và số cực từ của dây quấn Stato", "—" },
                    new[] { "~s~, ~s~_{đm}, ~s~_{m}", "Hệ số trượt, hệ số trượt định mức và hệ số trượt tới hạn", "— (hoặc %)" },
                    new[] { "~δ~", "Chiều dày khe hở không khí giữa Stato và Rôto", "mm" },
                    new[] { "~W~_{~A~}, ~W~_{~B~}", "Dây quấn chính (pha làm việc) và dây quấn phụ (pha mở máy)", "vòng" },
                    new[] { "~k~_{dq}, ~k~_{dq~A~}, ~k~_{dq~B~}", "Hệ số dây quấn tổng quát, dây quấn chính và dây quấn phụ", "—" },
                    new[] { "~F~_{~m~}, ~F~_{1}, ~F~_{2}", "Biên độ sức từ động đập mạch, sóng thuận và sóng ngược", "A (At)" },
                    new[] { "~U~_{1}, ~I~_{1}, ~I~_{0~A~}, ~I~_{0~B~}", "Điện áp nguồn, dòng điện Stato, dòng từ hóa nhánh thuận và nhánh ngược", "V, A" },
                    new[] { "~E~_{1~A~}, ~E~_{1~B~}, ~E~'_{2~A~}, ~E~'_{2~B~}", "Sức điện động cảm ứng Stato và rôto quy đổi theo hai nhánh thuận – ngược", "V" },
                    new[] { "~r~_{1}, ~x~_{1}, ~r~'_{2}, ~x~'_{2}", "Điện trở, điện kháng tản dây quấn Stato và rôto đã quy đổi về Stato", "Ω" },
                    new[] { "~Z~_{~m~} = ~r~_{~m~} + ~jx~_{~m~}", "Tổng trở nhánh từ hóa (mạch kích từ)", "Ω" },
                    new[] { "~Z~'_{2~A~}, ~Z~'_{2~B~}", "Tổng trở mạch rôto quy đổi ứng với từ trường thuận và từ trường ngược", "Ω" },
                    new[] { "~M~, ~M~_{~A~}, ~M~_{~B~}, ~M~_{kđ}", "Mômen tổng, mômen thuận, mômen ngược và mômen khởi động", "N·m" },
                    new[] { "~P~_{1}, ~P~_{đt}, ~P~_{cơ}, ~P~_{2}", "Công suất điện vào, công suất điện từ, công suất cơ và công suất đầu trục", "W" },
                    new[] { "~C~_{k}, ~C~_{lv}, ~R~_{k}", "Tụ điện khởi động, tụ điện làm việc và điện trở mở máy mắc nối tiếp pha phụ", "µF, Ω" },
                    new[] { "~η~, cos~φ~", "Hiệu suất làm việc và hệ số công suất của động cơ", "— (hoặc %)" }
                },
                new[] { 2050, 5438, 1300 }, null, false, 10.5);

            // 5. DANH MỤC BẢNG BIỂU
            b.AddFrontTitle("DANH MỤC BẢNG BIỂU", true, true);
            b.InsertLotPlaceholder();

            // 6. DANH MỤC HÌNH VẼ
            b.AddFrontTitle("DANH MỤC HÌNH VẼ", true, true);
            b.InsertLofPlaceholder();

            b.EndFrontMatterStartMainBody();
        }

        static void BuildIntroductionAndChapters1To2(HaUIDocxBuilder b, string figsDir)
        {
            // ========== SECTION 3: MAIN BODY (Arabic numerals 1, 2, 3...) ==========
            // MỞ ĐẦU (starts immediately on page 1 after section break — no pageBreakBefore!)
            b.AddChapter("MỞ ĐẦU", false);

            b.AddPara("**1. Tính cấp thiết của đề tài**", false, true, "left", 60);
            b.AddPara("Trong tiến trình hiện đại hóa công nghiệp, tự động hóa dân dụng và phát triển thiết bị thông minh, máy điện quay đóng vai trò là phần tử biến đổi năng lượng điện – cơ cốt lõi [1], [4]. Mặc dù động cơ không đồng bộ ba pha chiếm ưu thế tuyệt đối ở dải công suất trung bình và lớn nhờ hệ thống lưới điện công nghiệp ba pha đối xứng, nhưng trong phạm vi sinh hoạt dân dụng, thương mại, văn phòng, y tế, hệ thống điều hòa không khí (HVAC) và các thiết bị cơ điện công suất nhỏ, nguồn điện phổ biến duy nhất sẵn có là lưới điện xoay chiều một pha 220 V – 50 Hz [1, tr. 319], [2]. Chính vì vậy, **động cơ không đồng bộ một pha** (Single-Phase Induction Motor — IM 1 pha) trở thành chủng loại động cơ có sản lượng chế tạo và mức độ phổ biến lớn bậc nhất hiện nay.");
            b.AddPara("Tuy nhiên, khác với động cơ ba pha có thể tự sinh ra từ trường quay tròn ngay khi cấp nguồn, động cơ không đồng bộ một pha chỉ tạo ra từ trường đập mạch trên một dây quấn duy nhất, dẫn đến mômen mở máy bằng không tại trạng thái đứng yên [1, tr. 320]. Việc lý giải trọn vẹn cơ chế vật lý thông qua thuyết hai từ trường quay, thiết kế cấu trúc dây quấn hai pha bất đối xứng kết hợp phần tử dịch pha, mô hình hóa chính xác bằng mạch điện thay thế hai nhánh thuận – ngược và đối chiếu cấu tạo của IM 1 pha trong bức tranh tổng thể gồm tám loại động cơ điện chính của hệ thống điều khiển tự động là yêu cầu học thuật trọng tâm của học phần *Máy điện trong thiết bị tự động và điều khiển (EE7215)* ở bậc đào tạo Thạc sĩ.");

            b.AddPara("**2. Mục tiêu và nhiệm vụ nghiên cứu**", false, true, "left", 40);
            b.AddPara("Tiểu luận nhằm đạt được các mục tiêu khoa học cụ thể sau đây:", true, false, "both", 60);
            b.AddBullet("Hệ thống hóa cấu tạo chi tiết động cơ IM 1 pha từ Stato, Rôto lồng sóc, khe hở không khí đến bộ phận phụ trợ mở máy và kết cấu cực lồi vòng ngắn mạch.", 40);
            b.AddBullet("Phân tích nguyên lý hoạt động theo thuyết hai từ trường quay (Ferraris), điều kiện tổng hợp từ trường quay tròn hai pha và tham số phần tử dịch pha.", 40);
            b.AddBullet("Đánh giá ưu nhược điểm, so sánh năm phương pháp mở máy đặc trưng cùng các phương pháp đảo chiều quay và điều chỉnh tốc độ.", 40);
            b.AddBullet("Xây dựng hệ phương trình điện từ, mạch thay thế, biểu thức mômen – công suất và mở rộng sang động cơ chấp hành không đồng bộ hai pha.", 40);
            b.AddBullet("Định vị ứng dụng thực tiễn của IM 1 pha và đối chiếu hệ thống về **cấu tạo giải phẫu** tám loại động cơ chính trong thiết bị tự động và điều khiển.", 60);

            b.AddPara("**3. Đối tượng và phạm vi nghiên cứu**", false, true, "left", 40);
            b.AddPara("Đối tượng nghiên cứu trọng tâm là **động cơ không đồng bộ một pha rôto lồng sóc** (công suất vài oát đến vài trăm oát [1, tr. 319]) cùng năm cấu hình mở máy tiêu biểu. Phạm vi nghiên cứu mở rộng sang động cơ chấp hành không đồng bộ hai pha (AC ServoMotor) [3, tr. 49–50] và so sánh cấu tạo tám loại động cơ chính trong học phần: Bước, Servo, BLDC, PMSM, IM 1 pha, Giảm tốc DD, Siêu âm và Tuyến tính [2], [3], [4].", true, false, "both", 80);

            b.AddPara("**4. Phương pháp nghiên cứu**", false, true, "left", 40);
            b.AddPara("Tiểu luận kết hợp ba nhóm phương pháp nghiên cứu chuyên ngành kỹ thuật điện:");
            b.AddBullet("*Tổng hợp và đối chiếu lý thuyết kinh điển:* Chuẩn hóa toàn bộ hệ thống ký hiệu, định luật điện từ và thông số kỹ thuật trực tiếp từ các giáo trình chuẩn [1]–[4].", 40);
            b.AddBullet("*Mô hình hóa toán học và giải tích mạch phức:* Phân tích sóng STĐ, đồ thị vectơ từ thông – dòng điện và mạch thay thế hai nhánh thuận – ngược để định lượng mômen và tổn hao.", 40);
            b.AddBullet("*So sánh trực quan theo giải phẫu cấu tạo:* Xây dựng sơ đồ mặt cắt mã hóa màu và bảng đối chiếu đa tiêu chí làm nổi bật điểm tương đồng và khác biệt của tám động cơ.", 40);

            b.AddPara("**5. Bố cục của tiểu luận**", false, true, "left", 40);
            b.AddPara("Ngoài phần Mở đầu, Kết luận và Tài liệu tham khảo, nội dung chính của tiểu luận gồm năm chương: **Chương 1** (*Tổng quan và cấu tạo động cơ không đồng bộ một pha*); **Chương 2** (*Nguyên lý hoạt động và lý thuyết từ trường quay*); **Chương 3** (*Đánh giá đặc tính, phương pháp mở máy và điều chỉnh tốc độ*); **Chương 4** (*Mô hình toán học, mạch điện thay thế và quan hệ năng lượng*); và **Chương 5** (*Ứng dụng thực tiễn và so sánh cấu tạo tám loại động cơ chính*).");

            // =========================================================================
            // CHƯƠNG 1. TỔNG QUAN VÀ CẤU TẠO ĐỘNG CƠ KHÔNG ĐỒNG BỘ MỘT PHA
            // =========================================================================
            b.AddChapter("CHƯƠNG 1. TỔNG QUAN VÀ CẤU TẠO ĐỘNG CƠ KHÔNG ĐỒNG BỘ MỘT PHA");

            b.AddH2("1.1. Tổng quan về động cơ không đồng bộ một pha");
            b.AddH3("1.1.1. Khái niệm, dải công suất và đặc điểm năng lượng");
            b.AddPara("Động cơ không đồng bộ một pha (Single-Phase Induction Motor — IM 1 pha) là loại máy điện xoay chiều làm việc dựa trên hiện tượng cảm ứng điện từ, trong đó dây quấn Stato được cấp trực tiếp từ lưới điện xoay chiều một pha, còn tốc độ quay ~n~ của rôto luôn khác (nhỏ hơn ở chế độ động cơ) so với tốc độ quay đồng bộ ~n~_{1} của từ trường khe hở không khí [1, tr. 238, 319]. Khác với máy điện một chiều có chổi than – cổ góp hay động cơ đồng bộ sử dụng nam châm vĩnh cửu, động cơ IM 1 pha sở hữu kết cấu cơ khí gọn nhẹ, bền bỉ, không phát sinh tia lửa điện chuyển mạch và có giá thành chế tạo đặc biệt thấp.");
            b.AddPara("Theo phân loại trong giáo trình kinh điển [1, tr. 319], động cơ không đồng bộ một pha thường được chế tạo ở dải công suất nhỏ, từ **vài oát đến vài trăm oát** (trong thực tế dân dụng và thương mại nhẹ có thể mở rộng đến khoảng 1,5–2,2 kW, hoặc dùng phương án chuyển đổi động cơ ba pha công suất không quá 1,7 kW chạy trên lưới một pha [1, tr. 326]). Một đặc điểm năng lượng rất đáng lưu ý khi so sánh trên cùng kích thước hình học lõi thép: nếu xét về lý thuyết điện từ, công suất của động cơ một pha chỉ đạt tối đa khoảng **70%** công suất của động cơ ba pha cùng cỡ; còn trong thực tế vận hành, do tác động đồng thời của từ trường quay ngược, tổn hao phụ lớn hơn và mức độ tận dụng rãnh Stato thấp hơn, công suất thực tế của động cơ một pha thường chỉ đạt **40% ÷ 50%** so với động cơ ba pha (ngoại trừ loại động cơ điện dung tụ làm việc thường trực có từ trường gần tròn cho mức tận dụng cao hơn) [1, tr. 319].");

            b.AddH3("1.1.2. Phân loại vị trí trong hệ thống máy điện điều khiển tự động");
            b.AddPara("Trong hệ thống phân loại máy điện dùng trong thiết bị tự động và điều khiển [2, tr. 2], [4, tr. 1–2], máy điện quay được chia thành hai phân hệ chức năng rõ rệt:");
            b.AddBullet("**Máy điện động lực công suất nhỏ:** Thực hiện nhiệm vụ biến đổi điện năng thành cơ năng dẫn động tải với yêu cầu ưu tiên về độ tin cậy, chi phí thấp, mômen làm việc ổn định và hiệu suất hợp lý. Động cơ không đồng bộ một pha là đại diện tiêu biểu nhất của nhóm này [2, tr. 2].");
            b.AddBullet("**Máy điện chấp hành và cung cấp tín hiệu:** Gồm động cơ chấp hành không đồng bộ hai pha (AC ServoMotor), động cơ chấp hành một chiều, động cơ bước, máy phát tốc và selsyn [3, tr. 49], [4, tr. 2]. Các máy này đòi hỏi độ nhạy cao, quán tính nhỏ, đặc tính cơ tuyến tính và khả năng dừng tức thời khi mất tín hiệu điều khiển.");
            b.AddPara("Chính sự phân định vai trò này giải thích vì sao động cơ IM 1 pha động lực được thiết kế với khe hở không khí nhỏ và điện trở rôto thấp để tối ưu hiệu suất, trong khi biến thể chấp hành không đồng bộ hai pha lại chủ đích tăng điện trở rôto để triệt tiêu hiện tượng tự quay (sẽ được phân tích định lượng tại Mục 4.3.2) [3, tr. 50].");

            b.AddH2("1.2. Cấu tạo phần tĩnh (Stato)");
            b.AddPara("Về tổng thể, kết cấu cơ – điện từ của động cơ không đồng bộ một pha gồm ba khối chính: phần tĩnh (Stato), phần quay (Rôto lồng sóc) cách nhau bởi khe hở không khí đều ~δ~, cùng các bộ phận phụ trợ mở máy và làm mát. Hình 1.1 trình bày cấu tạo mặt cắt tổng thể các thành phần chính của một động cơ không đồng bộ một pha tiêu chuẩn [1, tr. 226–228].");
            b.AddFigure("Hình 1.1.", "Cấu tạo mặt cắt tổng thể động cơ không đồng bộ một pha [1, tr. 226–228].", Fig(figsDir, "fig1_1_overview.png"), 12.2, 8.2);

            b.AddH3("1.2.1. Vỏ máy, nắp máy và lõi thép kỹ thuật điện");
            b.AddPara("Vỏ máy có nhiệm vụ cố định vững chắc lõi thép Stato, bảo vệ toàn bộ kết cấu điện từ bên trong khỏi bụi bẩn, ẩm ướt và va đập cơ học, đồng thời tản nhiệt sinh ra từ tổn hao đồng và tổn hao sắt ra môi trường xung quanh [1, tr. 226]. Vỏ máy không tham gia dẫn từ thông chính nên thường được đúc bằng **gang** (hoặc hợp kim nhôm đúc ở máy cỡ nhỏ nhằm giảm khối lượng và tăng hệ số truyền nhiệt) hoặc chế tạo từ **thép tấm uốn hàn** có gân tản nhiệt dọc thân; hai đầu thân máy lắp hai nắp máy chứa ổ bi đỡ trục rôto đảm bảo đồng tâm.");
            b.AddPara("Lõi thép Stato là phần dẫn từ chính chịu tác động của từ trường xoay chiều tần số lưới ~f~_{1} = 50 Hz. Để hạn chế mạnh dòng điện xoáy (dòng Foucault) và giảm tổn hao sắt từ, lõi thép Stato không đúc liền khối mà được ghép từ các **lá thép kỹ thuật điện (KTĐ)** cán mỏng có chiều dày tiêu chuẩn **0,5 mm** (phổ biến 0,35 ÷ 0,5 mm tùy cấp công suất), hai mặt mỗi lá thép đều được phủ lớp sơn cách điện mỏng trước khi ép chặt thành khối trụ rỗng [1, tr. 226]. Mặt trong lõi thép Stato được dập các rãnh hình bán nguyệt hoặc hình quả lê dạng **rãnh nửa kín** nhằm vừa thuận tiện lồng dây quấn men, vừa giữ độ nhấp nhô từ dẫn khe hở không khí ở mức tối thiểu. Kết cấu chi tiết lá thép KTĐ và rãnh Stato được minh họa trên Hình 1.2.");
            b.AddFigure("Hình 1.2.", "Kết cấu lá thép kỹ thuật điện ghép lõi Stato và rãnh nửa kín [1, tr. 226].", Fig(figsDir, "fig1_2_stator_core.png"), 12.2, 8.2);

            b.AddH3("1.2.2. Hệ thống dây quấn Stato hai pha và sơ đồ trải đồng tâm");
            b.AddPara("Mặc dù mang tên gọi là động cơ một pha (vì đấu trực tiếp vào nguồn xoay chiều một pha), nhưng xét về bản chất cấu tạo dây quấn, phần lớn động cơ không đồng bộ một pha công suất nhỏ thực chất là **máy điện hai pha bất đối xứng** [1, tr. 319], [2, tr. 14]. Trong các rãnh Stato bố trí hai bộ dây quấn độc lập về mạch điện và đặt lệch nhau một góc điện **90°** trong không gian:");
            b.AddBullet("**Dây quấn chính (dây quấn làm việc ~W~_{~A~}):** Chiếm khoảng **2/3 số rãnh Stato**, sử dụng dây đồng tráng men có tiết diện lớn, số vòng dây tương đối nhiều nên có điện trở nhỏ và điện cảm lớn (~x~_{~A~} ≫ ~r~_{~A~}). Cuộn ~W~_{~A~} làm việc liên tục trong suốt quá trình vận hành của động cơ [1, tr. 319], [2, tr. 16].");
            b.AddBullet("**Dây quấn phụ (dây quấn mở máy ~W~_{~B~}):** Chiếm khoảng **1/3 số rãnh Stato** còn lại, đặt lệch pha không gian đúng 90° điện so với cuộn chính. Tùy phương án mở máy, cuộn phụ có thể được quấn bằng dây tiết diện nhỏ hơn (tăng điện trở để tạo góc lệch pha và ngắt sau khởi động) hoặc quấn cùng cấp độ chịu nhiệt để làm việc lâu dài cùng tụ điện thường trực [1, tr. 323–324].");
            b.AddPara("Cách bố trí hình học của hai dây quấn ~W~_{~A~} và ~W~_{~B~} lệch 90° điện trong không gian Stato được trình bày rõ trên Hình 1.3.");
            b.AddFigure("Hình 1.3.", "Phân bố không gian dây quấn chính ~W~_{~A~} và dây quấn phụ ~W~_{~B~} lệch 90° điện [2, tr. 16].", Fig(figsDir, "fig1_3_windings_90deg.png"), 11.8, 8.2);

            b.AddPara("Trong công nghiệp chế tạo động cơ một pha, kiểu dây quấn được ưa chuộng nhất là **dây quấn một lớp đồng tâm bước phân bố**, trong đó mỗi nhóm bối dây gồm nhiều bối lồng đồng tâm có số vòng phân bố gần theo quy luật hình sin nhằm làm suy giảm các sóng điều hòa không gian bậc cao (bậc 3, 5, 7) gây méo mômen và tiếng ồn từ [1, tr. 251], [2, tr. 17]. Xét ví dụ chuẩn trong tài liệu [2, tr. 17] với Stato có ~N~_{~s~} = 24 rãnh và số cực từ 2~p~ = 2 (~p~ = 1 đôi cực), góc lệch điện giữa hai rãnh kề nhau là ~α~_{~es~} = 2~πp~/~N~_{~s~} = 360°/24 = 15° điện; hai cực từ của pha chính ~W~_{~A~} chiếm 16 rãnh (mỗi cực 8 rãnh, chia thành 4 bối đồng tâm) và pha phụ ~W~_{~B~} chiếm 8 rãnh đặt chính giữa góc 90° điện (6 bước rãnh) so với trục từ pha chính, như thể hiện trên Hình 1.4.");
            b.AddFigure("Hình 1.4.", "Sơ đồ trải dây quấn đồng tâm Stato 24 rãnh (2~p~ = 2, ~α~_{~es~} = 15° điện) [2, tr. 17].", Fig(figsDir, "fig1_4_winding_24slot.png"), 14.4, 6.0);

            b.AddH2("1.3. Cấu tạo phần quay (Rôto lồng sóc) và khe hở không khí");
            b.AddH3("1.3.1. Kết cấu rôto lồng sóc và kỹ thuật vát nghiêng rãnh");
            b.AddPara("Hầu hết động cơ không đồng bộ một pha đều sử dụng **rôto lồng sóc** (squirrel-cage rotor) do kết cấu cực kỳ chắc chắn, không cần vành trượt – chổi than và không đòi hỏi bảo trì mạch điện rôto [1, tr. 227–228]. Lõi thép rôto cũng được ghép từ các lá thép KTĐ dập rãnh xung quanh chu vi ngoài và ép chặt trực tiếp lên trục thép quay. Trong các rãnh rôto đặt các thanh dẫn bằng **nhôm đúc áp lực nguyên khối** (ở động cơ công suất nhỏ và trung bình) hoặc thanh đồng (ở một số máy chuyên dụng); hai đầu tất cả các thanh dẫn được nối ngắn mạch bởi hai **vòng ngắn mạch** đúc liền cánh quạt làm mát ở hai mặt đầu [1, tr. 227].");
            b.AddPara("Vì điện áp cảm ứng trên từng thanh dẫn lồng sóc có giá trị rất nhỏ (vài vôn) nên thanh dẫn nhôm/đồng đúc trực tiếp trong rãnh lõi thép **không cần bọc cách điện** với lõi sắt [1, tr. 227]. Đặc biệt, ở động cơ cỡ nhỏ, các rãnh rôto thường không đặt song song với trục quay mà được **vát nghiêng một góc chéo** (thường xấp xỉ một bước răng Stato ~t~_{1}) như minh họa trên Hình 1.5. Kỹ thuật vát nghiêng rãnh mang lại ba hiệu quả kỹ thuật quan trọng: triệt tiêu mômen bám dính (cogging torque) khiến rôto bị khóa tại vị trí đứng yên, suy giảm mạnh sóng điều hòa răng bậc cao và giảm rõ rệt tiếng ồn – rung động điện từ khi vận hành [1, tr. 228].");
            b.AddFigure("Hình 1.5.", "Kết cấu rôto lồng sóc đúc nhôm và kỹ thuật vát nghiêng rãnh rôto [1, tr. 227–228].", Fig(figsDir, "fig1_5_rotor_cage.png"), 12.2, 8.2);

            b.AddH3("1.3.2. Vai trò điện từ của khe hở không khí");
            b.AddPara("Nằm giữa mặt trong của lõi thép Stato và mặt ngoài của lõi thép Rôto là **khe hở không khí ~δ~**. Do không khí có độ từ thẩm ~μ~_{0} nhỏ hơn hàng nghìn lần so với thép kỹ thuật điện nên khe hở không khí chiếm phần lớn từ trở của toàn bộ mạch từ chính. Trong động cơ không đồng bộ công suất nhỏ, khe hở không khí được chế tạo đồng đều theo chu vi và có giá trị **rất nhỏ, thường từ 0,2 mm đến 1,0 mm** [1, tr. 228].");
            b.AddPara("Hình 1.6 minh họa đường đi của từ thông chính khép kín qua lõi thép Stato, hai lần vượt qua khe hở không khí ~δ~ và đi qua lõi thép Rôto. Nếu tăng khe hở ~δ~, từ trở mạch từ tăng mạnh kéo theo dòng điện từ hóa không tải ~I~_{0} tăng vọt, làm giảm nghiêm trọng hệ số công suất cos~φ~ và giảm hiệu suất động cơ. Ngược lại, khe hở ~δ~ cũng không thể thu nhỏ tùy ý dưới giới hạn công nghệ gia công cơ khí vì sẽ làm tăng nguy cơ cọ xát rôto – stato do độ võng trục, dung sai ổ bi và tăng tổn hao phụ bề mặt răng [1, tr. 228].");
            b.AddFigure("Hình 1.6.", "Khe hở không khí ~δ~ và mạch dẫn từ thông chính giữa Stato và Rôto [1, tr. 228].", Fig(figsDir, "fig1_6_airgap.png"), 12.2, 8.2);

            b.AddH2("1.4. Bộ phận phụ trợ mở máy và kết cấu Stato cực lồi vòng ngắn mạch");
            b.AddH3("1.4.1. Tụ điện mở máy, tụ làm việc, điện trở phụ và bộ ngắt ly tâm");
            b.AddPara("Nhằm khắc phục nhược điểm không thể tự mở máy của hệ thống một pha, động cơ IM 1 pha được bổ sung các phần tử phụ trợ nối tiếp với dây quấn phụ ~W~_{~B~} [1, tr. 319, 323–324]:");
            b.AddBullet("**Tụ điện khởi động (~C~_{k}):** Thường là tụ hóa không phân cực có điện dung lớn (vài chục đến vài trăm µF) nhưng chỉ thiết kế làm việc ngắn hạn trong vài giây lúc mở máy để tạo góc lệch pha dòng điện gần 90° và sinh mômen khởi động rất lớn.");
            b.AddBullet("**Tụ điện làm việc (~C~_{lv}):** Là tụ giấy/màng dầu (film/oil capacitor) chịu điện áp xoay chiều liên tục, có điện dung nhỏ hơn tụ khởi động nhưng cho phép đấu thường trực cùng cuộn phụ để cải thiện hệ số công suất cos~φ~, giảm độ đập mạch mômen và nâng hiệu suất xác lập.");
            b.AddBullet("**Điện trở phụ mở máy (~R~_{k}):** Có thể là điện trở ngoài hoặc chính điện trở nội cao của cuộn phụ quấn dây tiết diện nhỏ nhằm dịch pha dòng điện ~I~_{~B~} so với dòng ~I~_{~A~}.");
            b.AddBullet("**Bộ ngắt ly tâm (CTLT):** Gắn đồng trục với rôto; khi tốc độ quay tăng đạt khoảng **75% ÷ 80% tốc độ đồng bộ ~n~_{1}**, lực ly tâm thắng lực lò xo làm mở tiếp điểm, tự động cắt dây quấn phụ và tụ khởi động ~C~_{k} (hoặc điện trở ~R~_{k}) ra khỏi lưới để bảo vệ chống quá nhiệt [1, tr. 319, 324]. Trong các máy nén tủ lạnh kín không thể lắp CTLT cơ khí, chức năng này được thay thế bởi rơle dòng điện hoặc nhiệt trở dương PTC.");
            b.AddPara("Cấu trúc và vai trò của bốn phần tử phụ trợ mở máy nêu trên được tổng hợp trực quan trên Hình 1.7.");
            b.AddFigure("Hình 1.7.", "Các bộ phận phụ trợ mở máy: tụ điện ~C~_{k}, ~C~_{lv}, điện trở ~R~_{k} và bộ ngắt ly tâm CTLT [1, tr. 319, 324].", Fig(figsDir, "fig1_7_aux_parts.png"), 14.8, 6.2);

            b.AddH3("1.4.2. Kết cấu Stato cực lồi có vòng đồng ngắn mạch và tổng hợp thông số cấu tạo");
            b.AddPara("Đối với nhóm động cơ một pha công suất siêu nhỏ (từ vài oát đến khoảng vài chục oát) yêu cầu giá thành cực thấp và không cần đảo chiều quay, người ta sử dụng kết cấu **động cơ vòng ngắn mạch** (shaded-pole motor) như trình bày trên Hình 1.8 [1, tr. 325]. Stato của máy có dạng **cực lồi** mang cuộn dây kích từ tập trung nối với lưới một pha; mỗi đầu cực từ được xẻ rãnh dọc để lồng một **vòng đồng ngắn mạch ~F~** (hoặc 1–2 vòng dây đồng tiết diện lớn khép kín) ôm khoảng **1/3 diện tích bề mặt cực từ** [1, tr. 325]. Kết cấu này loại bỏ hoàn toàn dây quấn phụ, tụ điện và bộ ngắt ly tâm, nhờ đó đạt độ tin cậy cơ học rất cao.");
            b.AddFigure("Hình 1.8.", "Kết cấu Stato cực lồi và vòng đồng ngắn mạch ~F~ ôm khoảng 1/3 cực từ [1, tr. 325].", Fig(figsDir, "fig1_8_shaded_pole.png"), 12.0, 8.2);

            b.AddPara("Để liên hệ trực tiếp giữa mô hình thiết kế và sản phẩm chế tạo công nghiệp, Hình 1.9 giới thiệu ảnh chụp thực tế cụm Stato (vỏ máy, lõi thép KTĐ, rãnh, lớp giấy cách điện rãnh và bối dây đồng men) cùng cụm Rôto lồng sóc thực tế (lõi thép ghép, thanh dẫn nhôm vát nghiêng, vòng ngắn mạch và cánh quạt đúc liền) trích từ tài liệu [2, tr. 12–13].");
            b.AddFigure("Hình 1.9.", "Ảnh chụp thực tế cụm Stato và Rôto lồng sóc của động cơ không đồng bộ một pha [2, tr. 12–13].", Fig(figsDir, "fig1_9_real_photos.png"), 14.8, 6.8);

            b.AddPara("Toàn bộ các bộ phận cấu thành, vật liệu chế tạo, thông số chuẩn và vai trò kỹ thuật của động cơ không đồng bộ một pha được hệ thống hóa trong Bảng 1.1.");
            b.AddTable("Bảng 1.1.", "Tổng hợp cấu tạo và thông số kỹ thuật chuẩn của động cơ IM 1 pha",
                new[] { "Bộ phận chính", "Vật liệu và kết cấu chế tạo", "Thông số chuẩn giáo trình", "Chức năng kỹ thuật chính" },
                new[] {
                    new[] { "**Vỏ máy & nắp máy**", "Gang đúc, hợp kim nhôm đúc hoặc thép tấm uốn hàn; có gân tản nhiệt và ổ bi đỡ trục.", "Không dẫn từ thông chính [1, tr. 226].", "Cố định lõi thép Stato, bảo vệ cơ học, đồng tâm trục và tản nhiệt." },
                    new[] { "**Lõi thép Stato**", "Ghép từ các lá thép KTĐ phủ sơn cách điện hai mặt; dập rãnh nửa kín mặt trong.", "Chiều dày lá thép 0,5 mm (phổ biến 0,35 ÷ 0,5 mm) [1, tr. 226].", "Dẫn từ thông chính xoay chiều và hạn chế tổn hao dòng xoáy Foucault." },
                    new[] { "**Dây quấn Stato**", "Hai dây quấn đồng tráng men ~W~_{~A~} (chính) và ~W~_{~B~} (phụ), thường quấn đồng tâm 1 lớp.", "~W~_{~A~} chiếm 2/3 rãnh, ~W~_{~B~} chiếm 1/3 rãnh, lệch nhau 90° điện [2, tr. 16–17].", "Tạo sức từ động tổng hợp hình thành từ trường quay trong khe hở." },
                    new[] { "**Rôto lồng sóc**", "Lõi thép KTĐ ghép ép lên trục; thanh nhôm/đồng đúc nối hai vòng ngắn mạch + cánh quạt.", "Thanh dẫn không cần cách điện; vát nghiêng chéo ≈ 1 bước răng [1, tr. 227–228].", "Cảm ứng dòng điện sinh mômen quay; vát rãnh triệt mômen bám và ồn." },
                    new[] { "**Khe hở không khí ~δ~**", "Khoảng hở đồng đều theo chu vi giữa mặt trong Stato và mặt ngoài Rôto.", "~δ~ = 0,2 ÷ 1,0 mm [1, tr. 228].", "Cho phép rôto quay tự do; giữ nhỏ để giảm dòng từ hóa ~I~_{0}, tăng cos~φ~." },
                    new[] { "**Phụ trợ mở máy / Vòng ~F~**", "Tụ ~C~_{k}, tụ ~C~_{lv}, điện trở ~R~_{k}, công tắc ly tâm CTLT; hoặc cực lồi có vòng đồng ~F~.", "CTLT ngắt ở 75 ÷ 80% ~n~_{1} [1, tr. 319]; vòng ~F~ ôm ≈ 1/3 cực từ [1, tr. 325].", "Tạo lệch pha thời gian giữa hai nhánh từ thông để tạo mômen khởi động." }
                },
                new[] { 1550, 2500, 2350, 2388 }, "Nguồn: Tổng hợp từ [1, tr. 226–228, 319, 324–325] và [2, tr. 12–17].", true, 11);

            // =========================================================================
            // CHƯƠNG 2. NGUYÊN LÝ HOẠT ĐỘNG VÀ LÝ THUYẾT TỪ TRƯỜNG QUAY
            // =========================================================================
            b.AddChapter("CHƯƠNG 2. NGUYÊN LÝ HOẠT ĐỘNG VÀ LÝ THUYẾT TỪ TRƯỜNG QUAY");

            b.AddH2("2.1. Nguyên lý cảm ứng điện từ và cơ chế tạo mômen quay");
            b.AddH3("2.1.1. Tốc độ đồng bộ, hệ số trượt và tần số dòng điện rôto");
            b.AddPara("Giả sử trong khe hở không khí giữa Stato và Rôto đã thiết lập được một từ trường quay có số đôi cực ~p~ và quay với tốc độ đồng bộ ~n~_{1}. Khi cấp nguồn xoay chiều tần số lưới ~f~_{1}, tốc độ quay đồng bộ ~n~_{1} (vòng/phút) và tốc độ góc đồng bộ ~ω~_{1} (rad/s) được xác định bởi hệ thức [1, tr. 238, 247]:");
            b.AddEquation(M.Cat(M.VarSub("n", "1"), M.Op("="), M.Frac(M.Cat(M.Txt("60"), M.VarSub("f", "1")), M.Var("p")), M.Txt("  ;    "), M.VarSub("ω", "1"), M.Op("="), M.Frac(M.Cat(M.Txt("2π"), M.VarSub("n", "1")), M.Txt("60")), M.Op("="), M.Frac(M.Cat(M.Txt("2π"), M.VarSub("f", "1")), M.Var("p"))), "(2.1)", true);
            b.AddPara("trong đó ~f~_{1} là tần số dòng điện nguồn Stato (Hz) và ~p~ là số đôi cực từ của dây quấn Stato. Với lưới điện Việt Nam ~f~_{1} = 50 Hz, các cấp tốc độ đồng bộ phổ biến tương ứng với ~p~ = 1, 2, 3 lần lượt là 3000, 1500 và 1000 vòng/phút.", false);
            b.AddPara("Để có sự chuyển động tương đối giữa từ trường quay và các thanh dẫn rôto, tốc độ thực tế ~n~ của rôto luôn nhỏ hơn tốc độ đồng bộ ~n~_{1}. Mức độ chênh lệch tốc độ này được đặc trưng bởi **hệ số trượt ~s~** và quyết định trực tiếp tần số dòng điện cảm ứng ~f~_{2} trong mạch rôto [1, tr. 238]:");
            b.AddEquation(M.Cat(M.Var("s"), M.Op("="), M.Frac(M.Cat(M.VarSub("n", "1"), M.Op("−"), M.Var("n")), M.VarSub("n", "1")), M.Txt("  ;    "), M.VarSub("f", "2"), M.Op("="), M.Var("s"), M.VarSub("f", "1")), "(2.2)", true);
            b.AddPara("Khi rôto đứng yên (~n~ = 0), ta có ~s~ = 1 và ~f~_{2} = ~f~_{1}. Khi động cơ làm việc ở chế độ định mức xác lập, hệ số trượt rất nhỏ, nằm trong khoảng **~s~_{đm} = 0,02 ÷ 0,05** (tức 2% ÷ 5%), tương ứng tốc độ quay định mức đạt ~n~_{đm} = (1 − ~s~_{đm})~n~_{1} ≈ 95% ÷ 98% ~n~_{1} và tần số dòng điện rôto thuận chỉ khoảng 1 ÷ 2,5 Hz [1, tr. 238]. Bảng 2.1 tổng hợp các thông số tốc độ và tần số rôto chuẩn xác tính trực tiếp từ (2.1)–(2.2) và (2.6) trên lưới điện Việt Nam ~f~_{1} = 50 Hz cho các cấp số đôi cực phổ biến ~p~ = 1, 2, 3.", false);
            b.AddTable("Bảng 2.1.", "Thông số tốc độ đồng bộ, tốc độ định mức và tần số dòng rôto trên lưới ~f~_{1} = 50 Hz",
                new[] { "Số cực (2~p~)", "Tốc độ đồng bộ ~n~_{1} (vòng/phút)", "Tốc độ góc ~ω~_{1} (rad/s)", "Tốc độ định mức ~n~_{đm} (~s~_{đm} = 2 ÷ 5%)", "Tần số rôto thuận ~f~_{2~A~} / ngược ~f~_{2~B~}" },
                new[] {
                    new[] { "2 cực (~p~ = 1)", "3000", "314,16", "2850 ÷ 2940 vòng/phút", "~f~_{2~A~} = 1,0 ÷ 2,5 Hz ; ~f~_{2~B~} = 97,5 ÷ 99,0 Hz" },
                    new[] { "4 cực (~p~ = 2)", "1500", "157,08", "1425 ÷ 1470 vòng/phút", "~f~_{2~A~} = 1,0 ÷ 2,5 Hz ; ~f~_{2~B~} = 97,5 ÷ 99,0 Hz" },
                    new[] { "6 cực (~p~ = 3)", "1000", "104,72", "950 ÷ 980 vòng/phút", "~f~_{2~A~} = 1,0 ÷ 2,5 Hz ; ~f~_{2~B~} = 97,5 ÷ 99,0 Hz" }
                },
                new[] { 1450, 1550, 1450, 1950, 2388 }, "Nguồn: Tính toán trực tiếp từ hệ thức (2.1), (2.2), (2.6) với ~s~_{đm} = 0,02 ÷ 0,05 theo [1, tr. 238, 320].", true, 10.5);

            b.AddH3("2.1.2. Cơ chế phát sinh sức điện động và lực điện từ quay rôto");
            b.AddPara("Theo định luật cảm ứng điện từ Faraday, từ trường quay với mật độ từ thông khe hở ~B~ quét qua các thanh dẫn rôto chiều dài hiệu dụng ~l~ với vận tốc tương đối ~v~_{tđ} sẽ cảm ứng trong mỗi thanh dẫn một sức điện động ~e~_{2} = ~Blv~_{tđ}. Vì các thanh dẫn lồng sóc được nối ngắn mạch bởi hai vòng đồng/nhôm ở hai đầu nên sức điện động cảm ứng lập tức sinh ra dòng điện cảm ứng ~i~_{2} khép kín trong lồng sóc [1, tr. 238].");
            b.AddPara("Dưới tác dụng tương hỗ giữa dòng điện cảm ứng ~i~_{2} và chính từ trường quay ~B~, theo định luật lực điện từ Laplace (quy tắc bàn tay trái), mỗi thanh dẫn chịu lực điện từ ~F~_{đt} = ~Bli~_{2} tiếp tuyến với bề mặt rôto. Tổng hợp các lực điện từ trên toàn bộ thanh dẫn lồng sóc tạo thành mômen điện từ quay kéo rôto chuyển động theo cùng chiều từ trường quay, duy trì điều kiện **0 < ~n~ < ~n~_{1}** (nếu ~n~ = ~n~_{1} thì ~v~_{tđ} = 0 dẫn đến ~e~_{2} = 0, ~i~_{2} = 0 và mômen điện từ triệt tiêu). Toàn bộ cơ chế vật lý bốn bước này được minh họa trên Hình 2.1.");
            b.AddFigure("Hình 2.1.", "Nguyên lý cảm ứng điện từ và cơ chế tạo lực điện từ quay rôto lồng sóc [1, tr. 238].", Fig(figsDir, "fig2_1_em_principle.png"), 12.0, 8.2);

            b.AddH2("2.2. Thuyết hai từ trường quay và bản chất không tự mở máy");
            b.AddH3("2.2.1. Phân tích sức từ động đập mạch thành hai sóng quay ngược chiều");
            b.AddPara("Xét trường hợp động cơ không đồng bộ một pha chỉ có duy nhất một dây quấn chính nối vào nguồn xoay chiều hình sin ~i~_{1}(~t~) = ~I~_{~m~}sin~ωt~. Dây quấn đứng yên trong không gian nên sức từ động (STĐ) sóng cơ bản sinh ra trong khe hở không khí là một **sóng đứng (từ trường đập mạch)** có trục từ cố định trong không gian và biên độ biến thiên hình sin theo thời gian. Theo công thức lượng giác kinh điển trong [1, tr. 169, CT (11-4a)], STĐ đập mạch này được phân tích chính xác thành tổng của hai sóng STĐ quay tròn có biên độ bằng nhau và bằng một nửa biên độ cực đại ~F~_{~m~}, quay với cùng tốc độ đồng bộ ~n~_{1} nhưng theo hai chiều ngược nhau:");
            b.AddEquation(M.Cat(M.VarSub("F", "m"), M.Txt("sin"), M.Var("ωt"), M.Txt("cos"), M.Var("α"), M.Op("="), M.Frac(M.Txt("1"), M.Txt("2")), M.VarSub("F", "m"), M.Txt("sin"), M.Paren(M.Cat(M.Var("ωt"), M.Op("−"), M.Var("α"))), M.Op("+"), M.Frac(M.Txt("1"), M.Txt("2")), M.VarSub("F", "m"), M.Txt("sin"), M.Paren(M.Cat(M.Var("ωt"), M.Op("+"), M.Var("α"))), M.Op("="), M.VarSub("F", "1"), M.Op("+"), M.VarSub("F", "2")), "(2.3)", true);
            b.AddPara("trong đó ~F~_{~m~} là biên độ sóng cơ bản của STĐ đập mạch, ~α~ là góc tọa độ không gian điện dọc chu vi khe hở, ~F~_{1} (hoặc ~Φ~_{~A~}) là thành phần từ trường quay thuận theo chiều quay rôto với tốc độ +~n~_{1}, còn ~F~_{2} (hoặc ~Φ~_{~B~}) là thành phần từ trường quay ngược chiều rôto với tốc độ −~n~_{1} [1, tr. 169, 320].", false);
            b.AddPara("Biên độ STĐ pha sóng cơ bản (bậc ~ν~ = 1) của một dây quấn xoay chiều một pha được xác định theo [1, tr. 179, CT (11-32)]:");
            b.AddEquation(M.Cat(M.VarSub("F", "f"), M.Op("="), M.Frac(M.Cat(M.Txt("2"), M.Sqrt(M.Txt("2"))), M.Txt("π")), M.Frac(M.Cat(M.Var("w"), M.VarSub("k", "dq1", true)), M.Var("p")), M.Var("I"), M.Op("≈"), M.Txt("0,9"), M.Frac(M.Cat(M.Var("w"), M.VarSub("k", "dq1", true)), M.Var("p")), M.Var("I")), "(2.4)", true);
            b.AddPara("trong đó ~w~ là số vòng dây nối tiếp của pha, ~k~_{dq1} là hệ số dây quấn sóng cơ bản và ~I~ là trị số hiệu dụng của dòng điện pha [1, tr. 179].", false);

            b.AddH3("2.2.2. Phân tích mômen thuận, mômen ngược và trạng thái đứng yên");
            b.AddPara("Nếu rôto đang quay theo chiều của từ trường thuận ~Φ~_{~A~} với tốc độ ~n~ (hệ số trượt thuận ~s~ = (~n~_{1} − ~n~)/~n~_{1}), thì đối với từ trường ngược ~Φ~_{~B~} quay ngược chiều ở tốc độ −~n~_{1}, hệ số trượt ngược sẽ là [1, tr. 320]:");
            b.AddEquation(M.Cat(M.VarSub("s", "B"), M.Op("="), M.Frac(M.Cat(M.Op("−"), M.VarSub("n", "1"), M.Op("−"), M.Var("n")), M.Cat(M.Op("−"), M.VarSub("n", "1"))), M.Op("="), M.Frac(M.Cat(M.VarSub("n", "1"), M.Op("+"), M.Var("n")), M.VarSub("n", "1")), M.Op("="), M.Txt("2"), M.Op("−"), M.Var("s")), "(2.5)", true);
            b.AddPara("Từ đó, hai hệ từ trường quay thuận và ngược cảm ứng trong rôto hai hệ dòng điện có tần số khác biệt nhau rõ rệt theo [1, tr. 320, CT (21-1), (21-2)]:");
            b.AddEquation(M.Cat(M.VarSub("f", "2A"), M.Op("="), M.Var("s"), M.VarSub("f", "1"), M.Txt("  ;    "), M.VarSub("f", "2B"), M.Op("="), M.Paren(M.Cat(M.Txt("2"), M.Op("−"), M.Var("s"))), M.VarSub("f", "1")), "(2.6)", true);
            b.AddPara("Mỗi từ trường quay tác dụng độc lập lên rôto lồng sóc tạo ra một mômen điện từ tương ứng: từ trường thuận tạo mômen kéo thuận ~M~_{~A~} > 0, còn từ trường ngược tạo mômen hãm ngược −~M~_{~B~} < 0. Mômen tổng trên trục động cơ là tổng đại số ~M~ = ~M~_{~A~} + (−~M~_{~B~}) = ~M~_{~A~} − ~M~_{~B~} [1, tr. 320, 323]. Tại trạng thái đứng yên (~n~ = 0, ~s~ = 1), hệ số trượt đối với cả hai từ trường đều bằng nhau (~s~ = 2 − ~s~ = 1), do đó hai từ thông ~Φ~_{~A~} = ~Φ~_{~B~}, hai thành phần mômen có độ lớn hoàn toàn bằng nhau nhưng ngược chiều (~M~_{~A~} = ~M~_{~B~}), khiến **mômen khởi động tổng bằng không (~M~_{kđ} = 0)** và động cơ tuyệt đối không thể tự quay [1, tr. 320]. Tuy nhiên, chỉ cần có một xung lực ban đầu (hoặc mômen phụ mở máy) đẩy rôto quay theo một chiều bất kỳ sao cho ~s~ < 1, sự mất đối xứng ngay lập tức xuất hiện (~M~_{~A~} > ~M~_{~B~}) và động cơ tiếp tục tự gia tốc đến điểm làm việc ổn định. Bản chất phân tích vectơ hai từ trường quay và đặc tính ~M~ = ~f~(~s~) theo Hình 21-2 [1, tr. 320] được thể hiện trực quan trên Hình 2.2.");
            b.AddFigure("Hình 2.2.", "Phân tích STĐ đập mạch thành hai từ trường quay ngược chiều và đặc tính mômen ~M~ = ~f~(~s~) [1, tr. 169, 320].", Fig(figsDir, "fig2_2_two_field_torque.png"), 14.0, 8.0);

            b.AddH2("2.3. Từ trường quay hai pha, điều kiện quay tròn và tham số pha phụ");
            b.AddH3("2.3.1. Biểu thức từ trường quay elip và điều kiện tạo từ trường quay tròn");
            b.AddPara("Để tạo ra mômen khởi động khác không ngay tại ~n~ = 0, động cơ một pha được bố trí thêm dây quấn phụ ~W~_{~B~} đặt lệch pha không gian góc ~θ~ (thông thường ~θ~ = 90° điện) so với dây quấn chính ~W~_{~A~}, và cho dòng điện hai pha lệch pha thời gian góc ~β~ [1, tr. 170–171], [2, tr. 18]. Trong trường hợp tổng quát khi biên độ STĐ hai pha không bằng nhau hoặc góc lệch pha khác 90°, quỹ đạo đầu mút vectơ STĐ tổng trong khe hở không khí vẽ nên một **hình elip** (từ trường quay elip) với bán trục lớn ~a~ = 2(~F~_{1} + ~F~_{2}) và bán trục nhỏ ~b~ = 2(~F~_{1} − ~F~_{2}) [1, tr. 170].");
            b.AddPara("Theo dẫn xuất chuẩn trong tài liệu [2, tr. 18], biên độ hai sóng STĐ quay thuận ~F~_{1} và quay ngược ~F~_{2} của hệ dây quấn hai pha lệch không gian góc ~θ~ và lệch thời gian góc ~β~ được cho bởi:");
            b.AddEquation(M.Sys(
                M.Cat(M.VarSub("F", "1"), M.Op("="), M.Frac(M.Txt("1"), M.Txt("2")), M.Sqrt(M.Cat(M.SubSup(M.Var("F"), M.Var("Am"), M.Txt("2")), M.Op("+"), M.SubSup(M.Var("F"), M.Var("Bm"), M.Txt("2")), M.Op("−"), M.Txt("2"), M.VarSub("F", "Am"), M.VarSub("F", "Bm"), M.Txt("cos"), M.Paren(M.Cat(M.Var("θ"), M.Op("+"), M.Var("β")))))),
                M.Cat(M.VarSub("F", "2"), M.Op("="), M.Frac(M.Txt("1"), M.Txt("2")), M.Sqrt(M.Cat(M.SubSup(M.Var("F"), M.Var("Am"), M.Txt("2")), M.Op("+"), M.SubSup(M.Var("F"), M.Var("Bm"), M.Txt("2")), M.Op("−"), M.Txt("2"), M.VarSub("F", "Am"), M.VarSub("F", "Bm"), M.Txt("cos"), M.Paren(M.Cat(M.Var("θ"), M.Op("−"), M.Var("β"))))))
            ), "(2.7)", true);
            b.AddPara("trong đó ~F~_{~Am~} và ~F~_{~Bm~} là biên độ STĐ đập mạch riêng rẽ của pha chính ~W~_{~A~} và pha phụ ~W~_{~B~}. Để triệt tiêu hoàn toàn thành phần quay ngược (~F~_{2} = 0), tức nhận được **từ trường quay tròn lý tưởng**, hai điều kiện cần và đủ phải đồng thời thỏa mãn [1, tr. 171], [2, tr. 18]:", false);
            b.AddEquation(M.Sys(
                M.Cat(M.VarSub("F", "Am"), M.Op("="), M.VarSub("F", "Bm"), M.Op("⇔"), M.VarSub("I", "A"), M.VarSub("k", "dqA", true), M.VarSub("W", "A"), M.Op("="), M.VarSub("I", "B"), M.VarSub("k", "dqB", true), M.VarSub("W", "B")),
                M.Cat(M.Var("θ"), M.Op("="), M.Var("β"), M.Op("="), M.Txt("90°"), M.Txt("  (tổng quát: "), M.Var("θ"), M.Op("+"), M.Var("β"), M.Op("="), M.Txt("180°"), M.Txt("  với  "), M.Var("F"), M.Op("="), M.VarSub("F", "Am"), M.Txt(")"))
            ), "(2.8)", true);
            b.AddPara("Lưu ý về quy ước dấu góc pha: khi ký hiệu góc lệch pha thời gian theo chiều dòng ~I~_{~B~} vượt trước ~I~_{~A~} một góc ~β~ (như công thức trong [2, tr. 18] với dấu trừ dưới căn), điều kiện quay tròn tương ứng ~F~_{2} = 0 đạt tại ~θ~ − ~β~ = 0 (tức ~θ~ = ~β~ = 90° điện, thỏa mãn đồng thời ~θ~ + ~β~ = 180°), cho từ trường quay tròn biên độ không đổi bằng ~F~_{~Am~} [1, tr. 171], [2, tr. 18].", false);

            b.AddH3("2.3.2. Hệ phương trình xác định tham số phần tử dịch pha và đồ thị vectơ tụ điện");
            b.AddPara("Trong thiết kế động cơ một pha có đấu thêm tổng trở phụ dịch pha ~Z~_{~C~} = ~r~_{~C~} + ~jx~_{~C~} nối tiếp với dây quấn phụ ~W~_{~B~}, gọi hệ số quy đổi số vòng hiệu dụng hai pha là ~k~ = (~w~_{~A~}~k~_{dq~A~})/(~w~_{~B~}~k~_{dq~B~}) và tỷ số điện áp nguồn đặt vào hai pha là ~α~ = ~U~_{~A~}/~U~_{~B~} (với lưới một pha chung thì ~α~ = 1). Theo phương pháp thành phần đối xứng trong [2, tr. 20], để đạt điều kiện từ trường quay tròn tại một chế độ trượt xác định (ứng với tổng trở thuận một pha ~Z~_{~A~1} = ~r~_{~A~1} + ~jx~_{~A~1}), điện trở phụ ~r~_{~C~} và điện kháng phụ ~x~_{~C~} phải nghiệm đúng hệ phương trình:");
            b.AddEquation(M.Sys(
                M.Cat(M.Var("α"), M.Sup(M.Var("k"), M.Txt("2")), M.VarSub("r", "A1"), M.Op("+"), M.Var("α"), M.VarSub("r", "C"), M.Op("−"), M.Var("k"), M.VarSub("x", "A1"), M.Op("="), M.Txt("0")),
                M.Cat(M.Var("α"), M.Sup(M.Var("k"), M.Txt("2")), M.VarSub("x", "A1"), M.Op("+"), M.Var("α"), M.VarSub("x", "C"), M.Op("+"), M.Var("k"), M.VarSub("r", "A1"), M.Op("="), M.Txt("0"))
            ), "(2.9)", true);
            b.AddPara("Giải hệ phương trình (2.9) cho thấy ~x~_{~C~} luôn mang dấu **âm** (~x~_{~C~} = −~k~^{2}~x~_{~A~1} − (~k~/~α~)~r~_{~A~1} < 0), chứng minh chặt chẽ về mặt toán học rằng phần tử dịch pha tối ưu nhất để đạt từ trường quay tròn phải mang tính **dung kháng (tụ điện ~C~)** với ~x~_{~C~} = −1/(~ωC~) [2, tr. 20]. Khi mắc tụ ~C~ nối tiếp với cuộn phụ ~W~_{~B~}, dòng điện cuộn chính ~I~_{~c~} trễ pha sau điện áp lưới ~U~ do tính cảm kháng lớn, trong khi dòng điện cuộn phụ ~I~_{~f~} vượt trước điện áp lưới ~U~ nhờ dung kháng tụ điện, tạo ra góc lệch pha thời gian giữa hai dòng điện xấp xỉ 90° như minh họa trên đồ thị vectơ Hình 2.3 (đối chiếu Hình 21-6 [1, tr. 324]).", false);
            b.AddFigure("Hình 2.3.", "Điều kiện tạo từ trường quay tròn hai pha và đồ thị vectơ mở máy bằng tụ điện [1, tr. 171, 324], [2, tr. 18].", Fig(figsDir, "fig2_3_circle_field_phasor.png"), 14.0, 8.0);

            b.AddH2("2.4. Nguyên lý tạo từ trường quay ở động cơ vòng ngắn mạch và chu trình làm việc");
            b.AddH3("2.4.1. Đồ thị vectơ từ thông cực chính và cực có vòng ngắn mạch");
            b.AddPara("Ở động cơ Stato cực lồi có vòng đồng ngắn mạch ~F~ (Hình 1.8), từ thông toàn phần do cuộn dây kích từ Stato sinh ra chia thành hai phần: phần từ thông chính ~Φ~_{~c~} đi qua phần cực không có vòng đồng (2/3 diện tích cực) và phần từ thông ~Φ~'_{~c~} xuyên qua phần cực mang vòng đồng ngắn mạch (1/3 diện tích cực) [1, tr. 325]. Sự biến thiên xoay chiều của ~Φ~'_{~c~} cảm ứng trong vòng đồng ~F~ một sức điện động ~E~_{~n~} chậm pha 90° so với ~Φ~'_{~c~}, sinh ra dòng điện ngắn mạch ~I~_{~n~} chậm pha góc ~φ~_{~n~} sau ~E~_{~n~}. Dòng điện ~I~_{~n~} lại tạo ra từ thông phản ứng ~Φ~_{~n~} cùng pha với nó. Từ thông tổng tại phần cực có vòng ngắn mạch là tổng vectơ [1, tr. 325]:");
            b.AddEquation(M.Cat(M.DotSub("Φ", "f"), M.Op("="), M.DotSub("Φ", "c", true), M.Op("+"), M.DotSub("Φ", "n")), "(2.10)", true);
            b.AddPara("Như thể hiện trên đồ thị vectơ Hình 2.4 (đối chiếu Hình 21-8 [1, tr. 325]), từ thông tổng ~Φ~_{~f~} tại phần cực có vòng đồng luôn **chậm pha về thời gian** một góc ~ψ~ so với từ thông ~Φ~_{~c~} tại phần cực không có vòng đồng. Kết quả là cực đại của từ thông quét liên tục từ phần cực không có vòng sang phần cực có vòng ngắn mạch, hình thành một từ trường quay elip không đều kéo rôto quay cố định theo chiều hướng về phía vòng ngắn mạch [1, tr. 325]. Do cấu trúc vòng đồng ~F~ gắn cố định trong lõi thép cực từ, động cơ vòng ngắn mạch không thể đảo chiều quay bằng phương pháp điện thông thường.", false);
            b.AddFigure("Hình 2.4.", "Đồ thị vectơ từ thông ~Φ~_{~f~} = ~Φ~'_{~c~} + ~Φ~_{~n~} và chiều quay của động cơ vòng ngắn mạch [1, tr. 325].", Fig(figsDir, "fig2_4_shaded_phasor.png"), 12.6, 8.2);

            b.AddH3("2.4.2. Chu trình bốn giai đoạn từ mở máy đến trạng thái xác lập");
            b.AddPara("Xét toàn trình vận hành thực tế của một động cơ không đồng bộ một pha điển hình có bộ ngắt ly tâm (như động cơ pha điện trở hoặc tụ khởi động), quá trình chuyển động cơ học của rôto tuân theo phương trình động lực học quay:");
            b.AddEquation(M.Cat(M.Var("J"), M.Frac(M.Cat(M.Txt("d"), M.Var("ω")), M.Cat(M.Txt("d"), M.Var("t"))), M.Op("="), M.Var("M"), M.Op("−"), M.VarSub("M", "c")), "(2.11)", true);
            b.AddPara("trong đó ~J~ là mômen quán tính quy đổi về trục rôto (kg·m^{2}), ~M~ là mômen điện từ động cơ và ~M~_{~c~} là mômen cản của tải. Diễn biến vận hành gồm bốn giai đoạn nối tiếp nhau như minh họa trên Hình 2.5 và tóm lược trong Bảng 2.2 [1, tr. 238, 319, 324].", false);
            b.AddFigure("Hình 2.5.", "Quỹ đạo mômen ~M~(~n~) và bốn giai đoạn từ mở máy đến làm việc xác lập của động cơ IM 1 pha [1, tr. 238, 319].", Fig(figsDir, "fig2_5_four_stages.png"), 14.8, 5.8);

            b.AddTable("Bảng 2.2.", "Đặc trưng điện – cơ qua bốn giai đoạn làm việc của động cơ IM 1 pha có CTLT",
                new[] { "Giai đoạn", "Phạm vi tốc độ / trượt", "Trạng thái mạch điện", "Bản chất vật lý và cân bằng mômen" },
                new[] {
                    new[] { "**1. Khởi động**", "~n~ = 0; ~s~ = 1", "Đóng đồng thời ~W~_{~A~} và ~W~_{~B~} (+ ~C~_{k} hoặc ~R~_{k}); CTLT đóng.", "Hai pha tạo từ trường quay elip/tròn ⇒ sinh ~M~_{kđ} > ~M~_{~c~}, phá trạng thái đứng yên." },
                    new[] { "**2. Tăng tốc**", "0 < ~n~ < 75% ~n~_{1}", "Cả hai cuộn dây ~W~_{~A~} và ~W~_{~B~} cùng tham gia dẫn điện.", "Mômen dư ~M~ − ~M~_{~c~} > 0 gia tốc rôto tăng tốc nhanh dọc đường đặc tính mở máy." },
                    new[] { "**3. Ngắt mạch phụ**", "~n~ ≈ 75 ÷ 80% ~n~_{1}", "CTLT tự động mở cắt ~W~_{~B~} và phần tử ~C~_{k}/~R~_{k} [1, tr. 319].", "Động cơ chuyển sang đặc tính làm việc của riêng cuộn chính ~W~_{~A~}, bảo vệ cuộn phụ khỏi quá nhiệt." },
                    new[] { "**4. Xác lập**", "~s~_{đm} = 2 ÷ 5% (~n~_{đm} ≈ 95 ÷ 98% ~n~_{1})", "Chỉ còn cuộn chính ~W~_{~A~} (hoặc thêm ~W~_{~B~} + ~C~_{lv} ở loại PSC/CSR).", "Do ~s~ nhỏ nên ~Φ~_{~A~} > ~Φ~_{~B~}, ~M~_{~A~} ≫ ~M~_{~B~}; hệ ổn định tại điểm làm việc ~M~ = ~M~_{~c~} [1, tr. 238, 323]." }
                },
                new[] { 1450, 1850, 2350, 3138 }, "Nguồn: Tổng hợp từ [1, tr. 238, 319, 323–324].", true, 11);
        }
    }
}
