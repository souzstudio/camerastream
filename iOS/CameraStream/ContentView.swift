import SwiftUI

struct ContentView: View {
    @StateObject private var streamManager = StreamManager()
    @State private var selectedMode: StreamMode = .camera
    @State private var serverIP: String = "192.168.1.100"
    @State private var showIPInput = false
    
    var body: some View {
        ZStack {
            Color.black.ignoresSafeArea()
            
            VStack(spacing: 0) {
                // Header
                HeaderView(isConnected: streamManager.isConnected)
                
                // Preview Area
                PreviewView(mode: selectedMode, streamManager: streamManager)
                
                // Server IP Input
                Button(action: { showIPInput.toggle() }) {
                    HStack {
                        Image(systemName: "network")
                        Text("Server: \(serverIP)")
                            .font(.system(size: 14))
                    }
                    .foregroundColor(.white.opacity(0.7))
                    .padding(.vertical, 8)
                }
                
                if showIPInput {
                    TextField("PC IP Address", text: $serverIP)
                        .textFieldStyle(RoundedBorderTextFieldStyle())
                        .padding(.horizontal, 24)
                        .keyboardType(.decimalPad)
                }
                
                // Mode Selector
                ModeSelector(selectedMode: $selectedMode)
                    .padding(.vertical, 20)
                
                // Connection Controls
                ConnectionControls(streamManager: streamManager, serverIP: serverIP)
                    .padding(.bottom, 40)
            }
        }
    }
}

enum StreamMode {
    case camera
    case screen
}
