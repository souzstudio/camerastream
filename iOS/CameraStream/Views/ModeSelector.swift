import SwiftUI

struct ModeSelector: View {
    @Binding var selectedMode: StreamMode
    
    var body: some View {
        HStack(spacing: 12) {
            ModeButton(
                icon: "video.fill",
                title: "Camera",
                isSelected: selectedMode == .camera
            ) {
                selectedMode = .camera
            }
            
            ModeButton(
                icon: "rectangle.on.rectangle",
                title: "Screen",
                isSelected: selectedMode == .screen
            ) {
                selectedMode = .screen
            }
        }
        .padding(.horizontal, 24)
    }
}

struct ModeButton: View {
    let icon: String
    let title: String
    let isSelected: Bool
    let action: () -> Void
    
    var body: some View {
        Button(action: action) {
            VStack(spacing: 8) {
                Image(systemName: icon)
                    .font(.system(size: 28))
                
                Text(title)
                    .font(.system(size: 14, weight: .medium))
            }
            .frame(maxWidth: .infinity)
            .padding(.vertical, 20)
            .background(isSelected ? Color.blue : Color.white.opacity(0.1))
            .foregroundColor(.white)
            .cornerRadius(12)
        }
    }
}
