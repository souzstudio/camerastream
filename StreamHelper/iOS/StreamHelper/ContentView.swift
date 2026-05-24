import SwiftUI

struct ContentView: View {
    @StateObject private var streamManager = ScreenStreamManager()
    @State private var serverIP = ""
    @State private var serverPort = "9001"
    
    var body: some View {
        VStack(spacing: 20) {
            Text("StreamHelper")
                .font(.largeTitle)
                .bold()
            
            if streamManager.isStreaming {
                VStack(spacing: 15) {
                    Text("Стрим активен")
                        .foregroundColor(.green)
                        .font(.headline)
                    
                    Text("Подключено к: \(streamManager.connectedIP)")
                        .font(.subheadline)
                    
                    Button("Остановить стрим") {
                        streamManager.stopStreaming()
                    }
                    .buttonStyle(.borderedProminent)
                    .tint(.red)
                }
            } else {
                VStack(spacing: 15) {
                    TextField("IP адрес ПК", text: $serverIP)
                        .textFieldStyle(.roundedBorder)
                        .autocapitalization(.none)
                        .keyboardType(.decimalPad)
                    
                    TextField("Порт", text: $serverPort)
                        .textFieldStyle(.roundedBorder)
                        .keyboardType(.numberPad)
                    
                    Button("Начать стрим экрана") {
                        streamManager.startStreaming(ip: serverIP, port: serverPort)
                    }
                    .buttonStyle(.borderedProminent)
                    .disabled(serverIP.isEmpty)
                }
            }
            
            if let error = streamManager.errorMessage {
                Text(error)
                    .foregroundColor(.red)
                    .font(.caption)
            }
        }
        .padding()
    }
}
