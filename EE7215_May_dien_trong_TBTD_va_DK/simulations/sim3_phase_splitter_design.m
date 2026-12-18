%% =========================================================================
%  SIM3: THONG SO TU DIEN TAO TU TRUONG QUAY TRON & QUY TICH STĐ [1, 2]
%  Hoc phan: EE7215 - May dien trong thiet bi tu dong va dieu khien (HaUI)
%  Nhom 5  : Nghiem Duc Binh, Nguyen Phi Hung | GVHD: TS. Phi Hoang Nha
%  Co so ly thuyet (doi chieu 100% giao trinh goc):
%    - [2] Tran Vinh Thai, Bai giang May dien trong DKTD (2008), tr. 20 (slide 39):
%          He dieu kien nhan tu truong quay tron:
%            alpha * k^2 * r_A1 + alpha * r_C - k * x_A1 = 0
%            alpha * k^2 * x_A1 + alpha * x_C + k * r_A1 = 0
%          voi k = (w_A * k_dqA) / (w_B * k_dqB),  alpha = U_A / U_B.
%    - [1] Vu Gia Hanh et al., May dien - Tap 1 (2006):
%          * Hinh 11-4, Hinh 11-5, tr. 170-171: Quy tich tu truong elip & tron
%          * Hinh 21-6, tr. 326: Do thi vecto dong dien khoi dong dung tu
%  Luu y: Bo tro khang Z_A1 su dung he don vi tuong doi (p.u.) minh hoa
%         nham kiem chung nghiem giai tich chinh xac x_C < 0.
%  Tuong thich: MATLAB R2018b+ va GNU Octave 6.0+
%% =========================================================================
clear; clc; close all;

%% 1. GIAI HE PHUONG TRINH TU TRUONG QUAY TRON [2, tr. 20, slide 39]
%  Xet dong co KDB 1 pha dung tu lam viec noi truc tiep luoi 1 pha:
%    U_A = U_B = U  =>  alpha = U_A / U_B = 1.0
%  Xet truong hop ly tuong dung tu thuan (r_C = 0) voi Z_A1 = r_A1 + j*x_A1 (p.u.):
alpha = 1.0;
r_A1  = 0.60;   % Phan thuc tong tro thu tu thuan pha A (p.u.)
x_A1  = 0.80;   % Phan ao tong tro thu tu thuan pha A (p.u.), cos(phi_A1) = 0.6
f_net = 50;     % Tan so luoi dien (Hz)

% Tu PT (1) khi r_C = 0:  alpha * k^2 * r_A1 - k * x_A1 = 0  =>  k = x_A1 / (alpha * r_A1)
k_opt  = x_A1 / (alpha * r_A1);
% Tu PT (2):  alpha * k^2 * x_A1 + alpha * x_C + k * r_A1 = 0
x_C_opt = -(k_opt^2 * x_A1) - (k_opt * r_A1) / alpha;

% Kiem chung thay nguoc vao ca hai PT goc trong [2, tr. 20]:
res1 = alpha * k_opt^2 * r_A1 + alpha * 0 - k_opt * x_A1;
res2 = alpha * k_opt^2 * x_A1 + alpha * x_C_opt + k_opt * r_A1;
assert(abs(res1) < 1e-12 && abs(res2) < 1e-12, 'Kiem chung nghiem tu truong tron that bai!');

fprintf('[Sim3 - Dieu kien tu truong quay tron [2, tr. 20]]\n');
fprintf('  Voi Z_A1 = %.2f + j%.2f p.u., alpha = %.1f, r_C = 0:\n', r_A1, x_A1, alpha);
fprintf('  -> Ty so vong day hieu dung k = (w_A*k_dqA)/(w_B*k_dqB) = %.4f\n', k_opt);
fprintf('  -> Dien khang noi tiep pha phu x_C = %.4f p.u. (< 0 -> BAT BUOC DUNG TU DIEN!)\n', x_C_opt);
fprintf('  -> Kiem chung sai so 2 PT: |res1| = %.1e, |res2| = %.1e\n', abs(res1), abs(res2));

% Kiem chung truc tiep bang tong tro nhanh phu theo dung he quy uoc [2, tr. 20]:
%   alpha*(k^2*Z_A1 + Z_C) = -j*k*Z_A1  =>  Z_B_tot = k^2*Z_A1 + (r_C + j*x_C)
%   I_A = U_A / Z_A1 = alpha*U_B / Z_A1 ;  I_B = U_B / Z_B_tot = (j / k) * I_A
%   => F_B_phasor = k * I_B = j * I_A = j * F_A_phasor  (|F_B|=|F_A|, lech 90 deg!)
Z_A1       = r_A1 + 1j * x_A1;
Z_B_tot    = (k_opt^2) * Z_A1 + 1j * x_C_opt;
I_A        = alpha / Z_A1;
I_B        = 1.0   / Z_B_tot;
F_A_phasor = I_A;
F_B_phasor = k_opt * I_B;
phase_diff_deg = mod(angle(F_B_phasor) - angle(F_A_phasor), 2*pi) * 180 / pi;
mag_ratio      = abs(F_B_phasor) / abs(F_A_phasor);
assert(abs(mag_ratio - 1.0) < 1e-12 && abs(phase_diff_deg - 90.0) < 1e-10, 'Kiem chung tu truong quay tron that bai!');
fprintf('  -> Kiem chung STĐ: |F_B|/|F_A| = %.6f, goc lech pha(I_B - I_A) = %.2f deg!\n', ...
    mag_ratio, phase_diff_deg);

%% 2. QUY TICH VECTO STĐ: DAP MACH -> ELIP -> TRON [1, Hinh 11-4, 11-5]
wt = linspace(0, 2*pi, 400);
figure('Name', 'Sim3 - Quy tich tu truong & Do thi vecto khoi dong [1, 2]', 'Color', 'w', 'Position', [70 80 1160 480]);

subplot(1, 2, 1); hold on; axis equal; grid on;
% Truong hop 1: 1 pha thuan (dap mach, F_B = 0)
Fx1 = cos(wt); Fy1 = zeros(size(wt));
% Truong hop 2: Le pha chua du (khoi dong dien tro, psi = 30 deg, F_B = 0.65*F_A)
Fx2 = cos(wt); Fy2 = 0.65 * cos(wt - 30*pi/180);
% Truong hop 3: Tu truong quay tron ly tuong (psi = 90 deg, F_B = F_A)
Fx3 = cos(wt); Fy3 = 1.00 * cos(wt - 90*pi/180);

plot(Fx1, Fy1, 'r-', 'LineWidth', 2.4, 'DisplayName', '1 pha dap mach (F_B = 0)');
plot(Fx2, Fy2, 'Color', '#d97706', 'LineStyle', '--', 'LineWidth', 2.0, ...
     'DisplayName', 'Tu truong elip (F_B = 0.65 F_A, \psi = 30^\circ)');
plot(Fx3, Fy3, 'Color', '#059669', 'LineStyle', '-', 'LineWidth', 2.3, ...
     'DisplayName', 'Tu truong quay tron (F_B = F_A, \psi = 90^\circ)');
xlim([-1.25 1.25]); ylim([-1.25 1.25]);
xlabel('Truc cuon chinh F_A (p.u.)'); ylabel('Truc cuon phu F_B (p.u.)');
title('Quy tich vecto STĐ khe ho khong khi [1, Hinh 11-4 & 11-5]');
legend('Location', 'southoutside');

%% 3. DO THI VECTO DONG DIEN KHOI DONG DUNG TU [1, Hinh 21-6, tr. 326]
I_tot = I_A + I_B;
subplot(1, 2, 2); hold on; axis equal; grid on;
quiver(0, 0, 1.0, 0, 0, 'k', 'LineWidth', 2.2, 'MaxHeadSize', 0.2, 'DisplayName', 'U_1 (goc pha 0^\circ)');
quiver(0, 0, real(I_A), imag(I_A), 0, 'b', 'LineWidth', 2.2, 'MaxHeadSize', 0.2, 'DisplayName', 'I_{dc} (pha chinh, cham pha)');
quiver(0, 0, real(I_B), imag(I_B), 0, 'r', 'LineWidth', 2.2, 'MaxHeadSize', 0.2, 'DisplayName', 'I_{dp} (pha phu co tu, vuot pha)');
quiver(0, 0, real(I_tot), imag(I_tot), 0, 'Color', '#059669', 'LineWidth', 2.4, 'MaxHeadSize', 0.2, 'DisplayName', 'I_1 = I_{dc} + I_{dp}');
plot([real(I_A) real(I_tot)], [imag(I_A) imag(I_tot)], 'k:', 'LineWidth', 1.0, 'HandleVisibility', 'off');
plot([real(I_B) real(I_tot)], [imag(I_B) imag(I_tot)], 'k:', 'LineWidth', 1.0, 'HandleVisibility', 'off');
xlabel('Phan thuc Re (p.u.)'); ylabel('Phan ao Im (p.u.)');
title(sprintf('Do thi vecto khoi dong dung tu [1, Hinh 21-6] (\\angle(I_{dp}, I_{dc}) = %.1f^\\circ)', phase_diff_deg));
legend('Location', 'southoutside');
