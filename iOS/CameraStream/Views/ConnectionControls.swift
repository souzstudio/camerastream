import SwiftUI

struct ConnectionControls: View {
    @ObservedObject var streamManager: StreamManager
    let serverIP: String
    
    var body: some View {
        VStack(spacing: 16) {
            // Connection Type Selector
            HStack(spacing: 12) {
                ConnectionTypeButton(
                    icon: "cable.connector",
                    title: "USB",
                    isSelected: streamManager.connectionType == .usb
                ) {
                    streamManager.connectionType = .usb
                }
                
                ConnectionTypeButton(
                    icon: "wifi",
                    title: "WiFi",
                    isSelected: streamManager.connectionType == .wifi
                ) {
                    streamManager.connectionType = .wifi
                }
            }
            
            // Start/Stop Button
            Button(action: {
                streamManager.toggleStreaming(serverIP: serverIP)
            }) {
                Text(streamManager.isStreaming ? "Stop Streaming" : "Start Streaming")
                    .font(.system(size: 18, weight: .semibold))
                    .foregroundColor(.white)
                    .frame(maxWidth: .infinity)
                    .padding(.vertical, 16)
                    .background(streamManager.isStreaming ? Color.red : Color.blue)
                    .cornerRadius(12)
            }
        }
        .padding(.horizontal, 24)
    }
}

struct ConnectionTypeButton: View {
    let icon: String
    let title: String
    let isSelected: Bool
    let action: () -> Void
    
    var body: some View {
        Button(action: action) {
            HStack {
                Image(systemName: icon)
                Text(title)
                    .font(.system(size: 14, weight: .medium))
            }
            .frame(maxWidth: .infinity)
            .padding(.vertical, 12)
            .background(isSelected ? Color.blue.opacity(0.3) : Color.white.opacity(0.1))
            .foregroundColor(.white)
            .cornerRadius(8)
        }
    }
}
