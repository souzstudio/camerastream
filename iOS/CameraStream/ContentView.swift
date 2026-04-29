import SwiftUI

struct ContentView: View {
    @StateObject private var streamManager = StreamManager()
    @State private var selectedMode: StreamMode = .camera
    
    var body: some View {
        ZStack {
            Color.black.ignoresSafeArea()
            
            VStack(spacing: 0) {
                // Header
                HeaderView(isConnected: streamManager.isConnected)
                
                // Preview Area
                PreviewView(mode: selectedMode, streamManager: streamManager)
                
                // Mode Selector
                ModeSelector(selectedMode: $selectedMode)
                    .padding(.vertical, 20)
                
                // Connection Controls
                ConnectionControls(streamManager: streamManager)
                    .padding(.bottom, 40)
            }
        }
    }
}

enum StreamMode {
    case camera
    case screen
}
