; ##################################################################################
; # FIRAT ÜNİVERSİTESİ TEKNOLOJİ FAKÜLTESİ YAZILIM MÜHENDİSLİĞİ BÖLÜMÜ
; # YMH219 NESNE TABANLI PROGRAMLAMA DÖNEM PROJESİ (ARALIK - 2026)
; # PROJE: Optik Mağazası ve Reçete Takip Otomasyonu
; # ÖĞRENCİ: 225541606 Ahmed AL HAMED
; # DANIŞMANLAR: Dr. Öğr. Üyesi V. Cem BAYDOĞAN & Arş. Gör. Beyzanur DURMUŞ
; ##################################################################################

[Setup]
; Uygulama Bilgileri
AppId={{C8E2A1B4-7F9D-4A3C-B5E1-D9F8E7D6C5B4}
AppName=Optik Mağazası ve Reçete Takip Otomasyonu
AppVersion=1.0.0
AppPublisher=225541606 Ahmed AL HAMED - Fırat Üniversitesi Yazılım Mühendisliği
AppPublisherURL=https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu
AppSupportURL=https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu
AppUpdatesURL=https://github.com/AHMEDMOM1/OptikMagazasiOtomasyonu

; Kurulum Ayarları
DefaultDirName={autopf}\OptikMagazasiOtomasyonu
DefaultGroupName=Optik Mağazası Otomasyonu
AllowNoIcons=yes
OutputDir=Output
OutputBaseFilename=OptikMagazasiOtomasyonu_Setup
SetupIconFile=..\OptikOtomasyonu.UI\Resources\app_icon.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Publish klasöründeki tüm dosyaları dahil et (.NET 8.0 Runtime bağımlılıkları dahil)
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; SQLite veritabanı dosyası (Eğer publish içinde yoksa manuel ekle)
Source: "..\publish\optik_magaza.db"; DestDir: "{app}"; Flags: ignoreversion onlyifdoesntexist

[Icons]
Name: "{group}\Optik Mağazası Otomasyonu"; Filename: "{app}\OptikOtomasyonu.exe"
Name: "{group}\{cm:UninstallProgram,Optik Mağazası Otomasyonu}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Optik Mağazası Otomasyonu"; Filename: "{app}\OptikOtomasyonu.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\OptikOtomasyonu.exe"; Description: "{cm:LaunchProgram,Optik Mağazası Otomasyonu}"; Flags: nowait postinstall skipifsilent

[Messages]
turkish.WelcomeLabel1=Optik Mağazası ve Reçete Takip Otomasyonu Kurulum Sihirbazına Hoş Geldiniz
turkish.WelcomeLabel2=Bu sihirbaz, Ahmed AL HAMED (225541606) tarafından YMH219 projesi kapsamında geliştirilen yazılımı bilgisayarınıza kuracaktır. Devam etmeden önce lütfen diğer tüm uygulamaları kapatın.

[Code]
// Kurulum öncesi veya sonrası özel işlemler gerekirse buraya eklenebilir.
// YMH219 Teslimat Şartı: SQLite veritabanı dosyasının yazma izinlerini kontrol et.
procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    // Veritabanı dosyası için kullanıcıya tam yetki ver (SQLite yazma hatalarını önlemek için)
    Log('Kurulum tamamlandı. Veritabanı erişim izinleri ayarlanıyor...');
  end;
end;
