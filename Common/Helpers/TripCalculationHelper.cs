using Common.DTOs;
using System;

namespace Common.Helpers
{
    public static class TripCalculationHelper
    {
        public static DriverSuggestionDTO CalculateScenarios(
            double distanceKm,
            double rawDrivingHours, // Tổng giờ lái 2 chiều (Khứ hồi)
            double waitTimeHours,
            double bufferHours,
            DateTime pickup,
            DateTime deadline)
        {
            var suggestion = new DriverSuggestionDTO
            {
                DistanceKm = distanceKm,
                EstimatedDurationHours = Math.Round(rawDrivingHours, 1)
            };

            // Deadline window (Thời gian khách cho phép để GIAO HÀNG - 1 chiều)
            double deliveryDeadlineWindow = (deadline - pickup).TotalHours;
            if (deliveryDeadlineWindow <= 0) deliveryDeadlineWindow = 0.1;

            // Tổng thời gian "chết" (Chờ + Buffer)
            double nonDrivingTime = waitTimeHours + bufferHours;

            // =====================================================================
            // KỊCH BẢN 1: SOLO (1 TÀI XẾ)
            // =====================================================================
            // 1. Nghỉ ngắn (Break): Cứ 4h lái nghỉ 15p
            double shortBreaks = (rawDrivingHours / 4.0) * 0.25;

            // 2. Nghỉ dài (Sleep): Luật lái max 10h/ngày. 
            double daysNeeded = rawDrivingHours / 10.0;
            int nightsToSleep = (int)Math.Floor(daysNeeded);
            double sleepTime = nightsToSleep * 10.0; // Giả sử nghỉ 10h mỗi đêm

            // Tổng thời gian trôi qua thực tế (Cho cả chuyến đi về)
            double soloElapsedTotal = rawDrivingHours + shortBreaks + sleepTime + nonDrivingTime;

            // Check khả thi về mặt SỨC KHỎE/LUẬT
            // Solo: Không được lái quá 10h/ca liên tục (nhưng ở đây đã tính ngủ nghỉ rồi nên ok).
            bool isSoloPhysicallyPossible = (rawDrivingHours <= 20); // Nếu > 20h lái ròng (tức >2 ngày) thì Solo rất mệt

            suggestion.SoloScenario = new DriverScenarioDTO
            {
                TotalElapsedHours = Math.Round(soloElapsedTotal, 1),
                DrivingHoursPerDriver = Math.Round(rawDrivingHours, 1),
                IsPossible = isSoloPhysicallyPossible,
                Message = $"1 Tài xế: Tổng hành trình ~{Math.Round(soloElapsedTotal, 1)}h."
            };

            // Warning Logic: Check xem LƯỢT ĐI có kịp deadline không
            double soloOneWayElapsed = soloElapsedTotal / 2;
            if (soloOneWayElapsed > deliveryDeadlineWindow)
            {
                suggestion.SoloScenario.Note = $"Lưu ý: Có thể trễ giờ giao hàng (Dự kiến trễ {(soloOneWayElapsed - deliveryDeadlineWindow):N1}h).";
            }
            if (!isSoloPhysicallyPossible) suggestion.SoloScenario.Note = "Quá sức khỏe (Khuyên dùng Team).";


            // =====================================================================
            // KỊCH BẢN 2: TEAM (2 TÀI XẾ)
            // =====================================================================
            // Hiệu suất 95% (Do đổi lái nhanh)
            double teamTotalElapsed = (rawDrivingHours / 0.95) + nonDrivingTime;

            suggestion.TeamScenario = new DriverScenarioDTO
            {
                TotalElapsedHours = Math.Round(teamTotalElapsed, 1),
                DrivingHoursPerDriver = Math.Round(rawDrivingHours / 2, 1), // Chia đôi giờ lái
                IsPossible = true,
                Message = $"2 Tài xế: Tổng hành trình ~{Math.Round(teamTotalElapsed, 1)}h."
            };

            // Check Deadline lượt đi
            double teamOneWayElapsed = teamTotalElapsed / 2;
            if (teamOneWayElapsed > deliveryDeadlineWindow)
            {
                suggestion.TeamScenario.Note = "Lưu ý: Có thể giao hàng trễ.";
            }

            // =====================================================================
            // KỊCH BẢN 3: EXPRESS (3 TÀI XẾ - Rất hiếm dùng đường bộ VN nhưng vẫn tính)
            // =====================================================================
            double expressElapsed = (rawDrivingHours / 0.98) + nonDrivingTime;

            suggestion.ExpressScenario = new DriverScenarioDTO
            {
                TotalElapsedHours = Math.Round(expressElapsed, 1),
                DrivingHoursPerDriver = Math.Round(rawDrivingHours / 3, 1),
                IsPossible = true,
                Message = "3 Tài xế (Chạy suốt)."
            };

            // =====================================================================
            // RECOMMENDATION (ĐỀ XUẤT)
            // =====================================================================
            if (suggestion.SoloScenario.IsPossible && string.IsNullOrEmpty(suggestion.SoloScenario.Note))
            {
                suggestion.SystemRecommendation = "SOLO";
                suggestion.RequiredHoursFromQuota = suggestion.SoloScenario.DrivingHoursPerDriver;
            }
            else
            {
                suggestion.SystemRecommendation = "TEAM";
                suggestion.RequiredHoursFromQuota = suggestion.TeamScenario.DrivingHoursPerDriver;
            }

            return suggestion;
        }
    }
}