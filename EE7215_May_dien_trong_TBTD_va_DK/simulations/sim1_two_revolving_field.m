%% =========================================================================
%  SIM1: PHAN TICH FERRARIS HAI TU TRUONG QUAY NGUOC CHIEU & DAC TINH M(s)
%  Hoc phan: EE7215 - May dien trong thiet bi tu dong va dieu khien (HaUI)
%  Nhom 5  : Nghiem Duc Binh, Nguyen Phi Hung | GVHD: TS. Phi Hoang Nha
%  Co so ly thuyet (doi chieu 100% giao trinh goc):
%    - [1] Vu Gia Hanh et al., May dien - Tap 1 (2006):
%          * CT (11-4a), tr. 169: Phan tich tu truong dap mach thanh 2 TT quay
%          * Hinh 21-2, tr. 320 : Dac tinh M_A(s), -M_B(s), M(s)
%          * Hinh 21-3, tr. 321 : Anh huong cua dien tro ro-to r'_2 den M(s)
%    - [3] Nguyen Trong Thang, Giao trinh May dien dac biet (2006):
%          * Hinh 3.15, tr. 51  : Dieu kien chong tu chay AC ServoMotor (s_m = 3.5)
%  Luu y: Cac tham so dien khang/dien tro trong mo phong dung he don vi tuong
%         doi (p.u.) chuan hoa de minh hoa dinh tinh & dinh luong dung quy luat
%         toan hoc cua giao trinh, KHONG bia dat catalogue dong co cu the.
%  Tuong thich: MATLAB R2018b+ va GNU Octave 6.0+
%% =========================================================================
clear; clc; close all;

%% 1. PHAN TICH FERRARIS: F1(x,t) = F_A(x,t) + F_B(x,t)  [1, CT 11-4a, tr. 169]
%  F1(x,t) = F_m * cos(omega*t) * cos(pi*x / tau)
%          = 0.5*F_m * cos(omega*t - pi*x/tau)   [Song thuan F_A]
%          + 0.5*F_m * cos(omega*t + pi*x/tau)   [Song nghich F_B]
x_over_tau = linspace(0, 2, 400);      % Toa do khong gian x / tau (1 chu ky cuc = 2*tau)
wt_list    = [0, pi/4, pi/2, 3*pi/4];  % 4 thoi diem pha omega*t
F_m        = 1.0;                      % Bien do chuan hoa (p.u.)

figure('Name', 'Sim1a - Phan tich Ferraris CT (11-4a)', 'Color', 'w', 'Position', [60 80 1080 680]);
for k = 1:length(wt_list)
    wt = wt_list(k);
    FA = 0.5 * F_m * cos(wt - pi * x_over_tau);
    FB = 0.5 * F_m * cos(wt + pi * x_over_tau);
    F1 = FA + FB;
    F1_direct = F_m * cos(wt) * cos(pi * x_over_tau);
    max_err = max(abs(F1 - F1_direct));
    assert(max_err < 1e-12, 'Kiem chung CT (11-4a) that bai!');

    subplot(2, 2, k);
    plot(x_over_tau, F1, 'k-', 'LineWidth', 2.2); hold on;
    plot(x_over_tau, FA, 'b--', 'LineWidth', 1.6);
    plot(x_over_tau, FB, 'r:', 'LineWidth', 1.8);
    grid on; ylim([-1.2 1.2]);
    xlabel('x / \tau (buoc cuc)'); ylabel('STĐ chuan hoa (p.u.)');
    title(sprintf('\\omega t = %.0f^\\circ  (sai so = %.1e)', wt*180/pi, max_err));
    if k == 1
        legend('F_1(x,t) = F_A + F_B (dap mach)', ...
               'F_A (quay thuan +x)', ...
               'F_B (quay nghich -x)', 'Location', 'southwest');
    end
end

%% 2. DAC TINH MO-MEN M_A(s), -M_B(s), M(s)  [1, Hinh 21-2, tr. 320]
%  Dung dang chuan hoa Kloss cho 2 thanh phan thuan (s) va nghich (2 - s):
%    M_A(s) = 2*M_max / (s/s_m + s_m/s)
%    M_B(s) = 2*M_max / ((2-s)/s_m + s_m/(2-s))
%    M(s)   = M_A(s) - M_B(s)
s = linspace(0.002, 1.998, 1200);
s_m_base = 0.20;   % He so truot toi han dien hinh dong co KDB long soc thuong
M_max    = 1.0;    % Mo-men cuc dai chuan hoa (p.u.)

MA = (2 * M_max) ./ (s ./ s_m_base + s_m_base ./ s);
MB = (2 * M_max) ./ ((2 - s) ./ s_m_base + s_m_base ./ (2 - s));
M_net = MA - MB;

% Kiem chung toan hoc tai s = 1 (dung yen): M_A(1) == M_B(1) => M(1) == 0
M_start = (2*M_max)/(1/s_m_base + s_m_base/1) - (2*M_max)/(1/s_m_base + s_m_base/1);
fprintf('[Sim1] Mo-men khoi dong tai s = 1: M(1) = %.6f p.u. (KHONG TU KHOI DONG!)\n', M_start);

figure('Name', 'Sim1b - Hinh 21-2 & Hinh 21-3 (Anh huong r''_2)', 'Color', 'w', 'Position', [100 100 1120 480]);

subplot(1, 2, 1);
plot(s, MA, 'b--', 'LineWidth', 1.7); hold on;
plot(s, -MB, 'r--', 'LineWidth', 1.7);
plot(s, M_net, 'k-', 'LineWidth', 2.4);
plot(1.0, 0.0, 'ro', 'MarkerSize', 8, 'MarkerFaceColor', 'r');
xline(1.0, 'k:', 'LineWidth', 1.1); yline(0.0, 'k-', 'LineWidth', 0.9);
grid on; xlim([0 2]); ylim([-1.2 1.2]);
xlabel('He so truot s'); ylabel('Mo-men chuan hoa M / M_{max}');
title('Phan tach mo-men M = M_A - M_B [1, Hinh 21-2]');
legend('M_A(s) (thuan)', '-M_B(s) (nghich)', 'M(s) = M_A - M_B', 's = 1, M_{kd} = 0', 'Location', 'northeast');

%% 3. KHAO SAT ANH HUONG DIEN TRO RO-TO r'_2 & AC SERVOMOTOR [1, Hinh 21-3; 3, Hinh 3.15]
%  Vi s_m ty le thuan voi dien tro ro-to r'_2 (s_m ~ r'_2 / x_n):
%    * r'_2, 3*r'_2, 5*r'_2, 10*r'_2  (Hinh 21-3, tr. 321)
%    * AC ServoMotor 2 pha mat tin hieu dieu khien: s_m = 3.5 (Hinh 3.15, [3, tr. 51])
subplot(1, 2, 2);
s_work = linspace(0.002, 1.0, 600);
sm_cases  = [0.15, 0.45, 0.75, 1.50, 3.50];
labels    = {'r''_2 (s_m = 0.15)', '3 r''_2 (s_m = 0.45)', '5 r''_2 (s_m = 0.75)', ...
             '10 r''_2 (s_m = 1.50)', 'AC Servo (s_m = 3.50, chong tu chay)'};
colors    = {'#1d4ed8', '#059669', '#d97706', '#9333ea', '#dc2626'};
styles    = {'-', '-', '--', '-.', '-'};

hold on;
for i = 1:length(sm_cases)
    sm = sm_cases(i);
    m_a = (2 * M_max) ./ (s_work ./ sm + sm ./ s_work);
    m_b = (2 * M_max) ./ ((2 - s_work) ./ sm + sm ./ (2 - s_work));
    m_t = m_a - m_b;
    lw = 1.8;
    if sm == 3.50, lw = 2.6; end
    plot(s_work, m_t, 'Color', colors{i}, 'LineStyle', styles{i}, 'LineWidth', lw, 'DisplayName', labels{i});
    fprintf('[Sim1] %-38s | max M(0<s<1) = %+.4f p.u.\n', labels{i}, max(m_t));
end
yline(0, 'k-', 'LineWidth', 1.1, 'HandleVisibility', 'off');
grid on; xlim([0 1]); ylim([-0.6 1.05]);
xlabel('He so truot s  (0 = dong bo, 1 = dung yen)');
ylabel('Mo-men tong hop M(s) / M_{max}');
title('Anh huong r''_2 [1, Hinh 21-3] & chong tu chay [3, Hinh 3.15]');
legend('Location', 'northeast');

fprintf('\n[KET LUAN] Khi s_m = 3.5 (r''_2 rat lon): M(s) < 0 voi moi s trong (0, 1) ->\n');
fprintf('           Mo-men la mo-men ham, triet tieu hoan toan hien tuong tu chay!\n');
