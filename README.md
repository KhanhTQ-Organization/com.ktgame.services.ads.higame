# Cấu hình quảng cáo HiGame

Chọn HiGame trong KTGame Settings hoặc bật `PUBLISHER_HIGAME` cho target. Điền ad unit của ứng dụng và bật SDK tương ứng trong project. Trình biên dịch chỉ đưa runtime HiGame vào target có symbol này.

## Hành vi đối chiếu với Fashion

| Đầu vào | Kết quả ở API package |
|---|---|
| Interstitial bị chặn bởi capping | AppsFlyer nhận `af_inters_call_show`. Qua capping mới gửi `af_inters_passed_capping_time`. Adapter ready mới gửi `af_inters_available`. |
| Rewarded | Offer gửi Firebase. Call show và available gửi AppsFlyer. Hoàn thành cần cả hai callback nhận thưởng và đóng. |
| App Open AdMob | Firebase nhận `ad_aoa_load`, `ad_aoa_load_fail`, `ad_aoa_show`, `ad_aoa_show_fail`. Hai nhánh lỗi gửi `hg_error_code`. |
| Paid impression | Banner, MREC, Interstitial, Rewarded, App Open gửi Firebase và AppsFlyer khi provider được bật. Giữ giá trị 0, bỏ giá trị âm. Nhãn là `Mrec` và `Rewarded`. |
| Remote Config | Capping dùng `inter_ad_capping_time` và `open_ad_capping_time`, đọc key cũ có tiền tố `hg_` khi key Fashion thiếu hoặc không đúng cấu trúc JSON. Banner và chế độ Banner/MREC đọc nhóm organic/others. Interstitial và MREC mặc định bật, App Open mặc định tắt. Banner và MREC refresh sau 10 giây hiển thị theo mặc định. |

Khi dùng refresh thủ công, đặt `refresh_time_banner` hoặc `refresh_time_mrec` bằng `0` để dừng refresh của định dạng tương ứng. Giá trị dương là số giây hiển thị giữa hai lần refresh. Giá trị thiếu, âm hoặc sai định dạng dùng mặc định 10 giây.

Project có thể ghi đè file trong `Resources/PublisherDefaults` bằng asset cùng tên ở gốc `Resources`. Các tên event Interstitial/Rewarded và provider thuộc revenue setting. Bốn event App Open, format doanh thu, payload và chế độ refresh nằm trong policy. Khác biệt về splash, UI và IAP thuộc phía ứng dụng.

## Thêm studio

1. Tạo package riêng, đặt `ktgame-publisher.json` ở gốc theo mẫu HiGame. ID và symbol phải duy nhất.
2. Đặt tên runtime assembly bắt đầu bằng `com.ktgame` để bộ đăng ký service tìm thấy. Dùng symbol đã khai báo làm `defineConstraints`. Đăng ký extension bằng `[Service(typeof(IAdPublisherExtension))]` và giữ constructor cho IL2CPP bằng `[Preserve]`.
3. Cung cấp profile trong `Runtime/Resources/PublisherDefaults`. Có thể kế thừa `PublisherAdExtensionBase`, tùy biến từng adapter hoặc cung cấp `IPublisherAdRulesProvider`. Bên gọi dùng API rules một lần cho mỗi yêu cầu trước khi show.
4. Thêm package rồi chọn symbol cho Android hoặc iOS. Editor đọc metadata độc lập với trạng thái biên dịch của assembly.
