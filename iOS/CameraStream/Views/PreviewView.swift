import SwiftUI

struct PreviewView: View {
    let mode: StreamMode
    @ObservedObject var streamManager: StreamManager
    
    var body: some View {
        ZStack {
            Rectangle()
                .fill(Color.gray.opacity(0.2))
            
            if streamManager.isStreaming {
                CameraPreviewRepresentable(streamManager: streamManager)
            } else {
                VStack(spacing: 16) {
                    Image(systemName: mode == .camera ? "camera.fill" : "rectangle.on.rectangle")
                        .font(.system(size: 60))
                        .foregroundColor(.white.opacity(0.3))
                    
                    Text(mode == .camera ? "Camera Preview" : "Screen Preview")
                        .font(.system(size: 18))
                        .foregroundColor(.white.opacity(0.5))
                }
            }
        }
        .cornerRadius(16)
        .padding(.horizontal, 24)
    }
}
