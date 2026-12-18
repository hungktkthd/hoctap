%% =========================================================================
%  SIM2: GIAI SO DO THAY THE PHUC IM 1 PHA & DIEU CHINH TOC DO BANG DIEN AP
%  Hoc phan: EE7215 - May dien trong thiet bi tu dong va dieu khien (HaUI)
%  Nhom 5  : Nghiem Duc Binh, Nguyen Phi Hung | GVHD: TS. Phi Hoang Nha
%  Co so ly thuyet (doi chieu 100% giao trinh [1] Vu Gia Hanh et al., 2006):
%    - Hinh 21-4, CT (21-3) .. (21-8), tr. 322-323:
%        Z_vao = Z_1 + Z_A + Z_B  (theo quy uoc [1, tr. 322], moi nhanh
%        thuan/nghich mang gia tri quy doi Z_m, r'_2/s, r'_2/(2-s) da tinh
%        he so 1/2 cho tung tu truong quay)
%        Z_A   = Z_m || (r'_2/s + j*x'_2)
%        Z_B   = Z_m || (r'_2/(2-s) + j*x'_2)
%        P_dt  = P_dtA - P_dtB ;  P_co = (1 - s)*(P_dtA - P_dtB)
%        p_Cu2 = s*P_dtA + (2 - s)*P_dtB ;  M = (1/omega_1)*(P_dtA - P_dtB)
%    - Hinh 19-14, CT (19-10), tr. 297 (Vi du chuan giao trinh):
%        n = n_1 * (1 - s / x^2),  x = U_1 / U_dm
%        Voi M_max/M_dm = 2, s_dm = 0.04 => s_m = 0.15, pham vi dieu chinh 15%.
%  Luu y: Bo thong so mach tuong duong o Phan 1 dung he don vi tuong doi
%         (p.u.) minh hoa, duoc kiem chung can bang cong suat den sai so 1e-12.
%         Vi du o Phan 2 dung DUNG 100% so lieu giao trinh [1, tr. 297].
%  Tuong thich: MATLAB R2018b+ va GNU Octave 6.0+
%% =========================================================================
clear; clc; close all;

%% 1. GIAI SO DO THAY THE PHUC IM 1 PHA [1, Hinh 21-4, CT 21-3..21-8, tr. 322-323]
%  Tham so minh hoa he don vi tuong doi (p.u.) theo dung Hinh 21-4 [1, tr. 322]
%  (moi khoi thuan A / nghich B mang Z_m = r_m + j*x_m va Z'_2A, Z'_2B):
U1  = 1.0;        % Dien ap pha dinh muc (p.u.)
r1  = 0.05;       % Dien tro day quan stato (p.u.)
x1  = 0.08;       % Dien khang tan stato (p.u.)
r2p = 0.03;       % Dien tro ro-to quy doi moi nhanh tu truong (p.u.)
x2p = 0.04;       % Dien khang tan ro-to quy doi moi nhanh (p.u.)
rm  = 0.05;       % Dien tro ton hao thep nhanh tu hoa (p.u.)
xm  = 1.10;       % Dien khang tu hoa chinh moi nhanh (p.u.)

Z1 = r1 + 1j * x1;
Zm = rm + 1j * xm;

s_vec = linspace(0.005, 1.0, 500);
N = length(s_vec);

I1_mag = zeros(1, N);  cos_phi = zeros(1, N);
P1_vec = zeros(1, N);  Pco_vec = zeros(1, N);
M_vec  = zeros(1, N);  eta_vec = zeros(1, N);
PdtA_v = zeros(1, N);  PdtB_v  = zeros(1, N);
pCu2A  = zeros(1, N);  pCu2B   = zeros(1, N);
max_balance_err = 0;

for k = 1:N
    s = s_vec(k);
    Z2A = r2p / s + 1j * x2p;
    Z2B = r2p / (2 - s) + 1j * x2p;

    % Mach song song Z_m || Z'_2A va Z_m || Z'_2B (dung Hinh 21-4, CT 21-7)
    ZA = (Zm * Z2A) / (Zm + Z2A);
    ZB = (Zm * Z2B) / (Zm + Z2B);

    Z_in = Z1 + ZA + ZB;
    I1   = U1 / Z_in;

    % Sdd nhanh thuan -E_1A va nghich -E_1B (theo Hinh 21-4, CT 21-7)
    E1A = I1 * ZA;
    E1B = I1 * ZB;

    % Dong dien ro-to quy doi I'_2A, I'_2B va dong tu hoa I_0A, I_0B
    I2A = E1A / Z2A;
    I2B = E1B / Z2B;
    ImA = E1A / Zm;
    ImB = E1B / Zm;

    % Cong suat dien tu (CT 21-8, tr. 323): P_dtA = I'_2A^2 * (r'_2/s)
    P_dtA = abs(I2A)^2 * (r2p / s);
    P_dtB = abs(I2B)^2 * (r2p / (2 - s));

    % Ton hao dong ro-to
    p_cu2A = s * P_dtA;
    p_cu2B = (2 - s) * P_dtB;

    % Cong suat co dien tu: P_co = (1 - s) * (P_dtA - P_dtB)
    P_co = (1 - s) * (P_dtA - P_dtB);

    % Cong suat dau vao & kiem chung bao toan nang luong:
    % P1 = p_Cu1 + p_FeA + p_FeB + P_dtA + P_dtB
    P1    = real(U1 * conj(I1));
    p_Cu1 = abs(I1)^2 * r1;
    p_Fe  = (abs(ImA)^2 + abs(ImB)^2) * rm;
    bal_err = abs(P1 - (p_Cu1 + p_Fe + P_dtA + P_dtB));
    bal_err2 = abs((P_dtA + P_dtB) - (p_cu2A + p_cu2B + P_co));
    max_balance_err = max([max_balance_err, bal_err, bal_err2]);

    I1_mag(k)  = abs(I1);
    cos_phi(k) = cos(angle(Z_in));
    P1_vec(k)  = P1;
    Pco_vec(k) = P_co;
    M_vec(k)   = P_dtA - P_dtB; % Mo-men dong bo (p.u. khi omega_1 = 1)
    PdtA_v(k)  = P_dtA;
    PdtB_v(k)  = P_dtB;
    pCu2A(k)   = p_cu2A;
    pCu2B(k)   = p_cu2B;
    if P1 > 0 && P_co > 0
        eta_vec(k) = P_co / P1;
    else
        eta_vec(k) = 0;
    end
end

fprintf('[Sim2] Kiem chung bao toan cong suat (CT 21-3..21-8): sai so cuc dai = %.3e p.u.\n', max_balance_err);
assert(max_balance_err < 1e-11, 'Kiem chung can bang nang luong that bai!');

% In gia tri tai s = 0.05 (che do lam viec dinh muc minh hoa)
[~, idx_op] = min(abs(s_vec - 0.05));
fprintf('[Sim2] Tai s = %.3f: |I1|=%.3f p.u., cos(phi)=%.3f, P_co=%.3f, eta_dt=%.1f%%, p_Cu2B/p_Cu2A=%.2f\n', ...
    s_vec(idx_op), I1_mag(idx_op), cos_phi(idx_op), Pco_vec(idx_op), ...
    eta_vec(idx_op)*100, pCu2B(idx_op)/pCu2A(idx_op));

figure('Name', 'Sim2a - So do thay the phuc & Can bang cong suat IM 1 pha', 'Color', 'w', 'Position', [60 70 1140 500]);
subplot(1, 2, 1);
plot(s_vec, M_vec, 'k-', 'LineWidth', 2.2); hold on;
plot(s_vec, Pco_vec, 'b--', 'LineWidth', 1.8);
plot(s_vec, eta_vec, 'g-.', 'LineWidth', 1.8);
plot(s_vec, cos_phi, 'm:', 'LineWidth', 1.9);
grid on; xlim([0 1]); ylim([-0.1 1.5]);
xlabel('He so truot s'); ylabel('Gia tri chuan hoa (p.u.)');
title('Dac tinh co & nang luong tu Hinh 21-4 (p.u.)');
legend('Mo-men M = P_{dtA} - P_{dtB}', 'Cong suat co P_{co}', ...
       'Hieu suat dien tu \eta_{dt}', 'He so cong suat cos\phi', 'Location', 'northeast');

subplot(1, 2, 2);
plot(s_vec, pCu2A, 'b-', 'LineWidth', 1.9); hold on;
plot(s_vec, pCu2B, 'r--', 'LineWidth', 2.0);
plot(s_vec, pCu2A + pCu2B, 'k-', 'LineWidth', 2.2);
grid on; xlim([0 1]);
xlabel('He so truot s'); ylabel('Ton hao dong ro-to (p.u.)');
title('Ton hao dong ro-to p_{Cu2A} = sP_{dtA} & p_{Cu2B} = (2-s)P_{dtB}');
legend('p_{Cu2A} (tu truong thuan)', 'p_{Cu2B} (tu truong nghich)', 'Tong p_{Cu2}', 'Location', 'northwest');

%% 2. VI DU CHUAN GIAO TRINH: DIEU CHINH TOC DO BANG DIEN AP [1, tr. 297, Hinh 19-14]
%  So lieu goc [1, tr. 297]:
%    k_m = M_max / M_dm = 2 ;  s_dm = 0.04
%    Tu CT Kloss: M_dm / M_max = 2 / (s_dm/s_m + s_m/s_dm) = 1/2
%      => s_dm/s_m + s_m/s_dm = 4  =>  (s_m/s_dm)^2 - 4*(s_m/s_dm) + 1 = 0
%      => s_m = s_dm * (2 + sqrt(3)) = 0.04 * 3.73205 = 0.14928 ~ 0.15!
%    Dien ap nho nhat giu duoc M = M_dm (tai dinh s = s_m):
%      x_min = sqrt(1 / k_m) = 1 / sqrt(2) = 0.7071 (U1 = 0.707 * U_dm)
k_m  = 2.0;
s_dm = 0.04;
s_m_exact = s_dm * (k_m + sqrt(k_m^2 - 1));
x_min     = 1 / sqrt(k_m);
fprintf('\n[Sim2 - Vi du chuan [1, tr. 297]]\n');
fprintf('  M_max/M_dm = %.1f, s_dm = %.2f => s_m = %.5f (~ 0.15 -> pham vi 15%%)\n', k_m, s_dm, s_m_exact);
fprintf('  Dien ap nho nhat tai tai dinh muc: x_min = %.4f (U_1 = 0.707 * U_dm)\n', x_min);

figure('Name', 'Sim2b - Dieu chinh toc do bang dien ap [1, Hinh 19-14, tr. 297]', 'Color', 'w', 'Position', [120 120 820 520]);
s_v = linspace(0.001, 1.0, 800);
n_pu = 1 - s_v;  % Toc do chuan hoa n / n_1
x_levels = [1.0, 0.85, x_min, 0.55];
x_colors = {'#1d4ed8', '#059669', '#d97706', '#dc2626'};

hold on;
for idx = 1:length(x_levels)
    x = x_levels(idx);
    M_curve = (x^2) * (2 * k_m) ./ (s_v ./ s_m_exact + s_m_exact ./ s_v);
    plot(M_curve, n_pu, 'Color', x_colors{idx}, 'LineWidth', 2.0, ...
         'DisplayName', sprintf('U_1 = %.3f U_{dm}', x));
end
% Tai mo-men khong doi M_c = 1.0 (M_dm) va tai quat gio M_c = (n/n_dm)^2
plot([1.0 1.0], [0 1], 'k--', 'LineWidth', 1.5, 'DisplayName', 'Tai M_c = M_{dm} = const');
M_fan = (n_pu ./ (1 - s_dm)).^2;
plot(M_fan, n_pu, 'k:', 'LineWidth', 1.8, 'DisplayName', 'Tai quat gio M_c \propto n^2');
yline(1 - s_m_exact, 'r:', 'LineWidth', 1.2, 'DisplayName', sprintf('Gioi han on dinh n_m = %.2f n_1 (s_m=0.15)', 1 - s_m_exact));

grid on; xlim([0 2.2]); ylim([0 1.05]);
xlabel('Mo-men M / M_{dm}'); ylabel('Toc do quay chuan hoa n / n_1');
title('Dieu chinh toc do bang thay doi dien ap Stato [1, Hinh 19-14, tr. 297]');
legend('Location', 'southwest');
