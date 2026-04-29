import Foundation
import Network
import AVFoundation
import CoreImage
import UIKit

class NetworkManager {
    private var listener: NWListener?
    private var connection: NWConnection?
    private let port: NWEndpoint.Port = 8888
    private var keepAliveTimer: Timer?
    private var currentFPS: Int = 30
    private var currentQuality: CGFloat = 0.8
    private var lastFrameTime: Date = Date()
    
    func startServer(type: ConnectionType) {
        // Not used - client mode only
    }
    
    func startClient(serverIP: String) {
        let host = NWEndpoint.Host(serverIP)
        connection = NWConnection(host: host, port: port, using: .tcp)
        setupConnection(connection!)
        connection?.start(queue: .main)
        print("Connecting to \(serverIP):\(port)")
        
        // Start keepalive to prevent disconnection
        startKeepAlive()
    }
    
    func stopServer() {
        keepAliveTimer?.invalidate()
        keepAliveTimer = nil
        connection?.cancel()
        listener?.cancel()
        connection = nil
        listener = nil
    }
    
    private func startKeepAlive() {
        keepAliveTimer?.invalidate()
        keepAliveTimer = Timer.scheduledTimer(withTimeInterval: 5.0, repeats: true) { [weak self] _ in
            guard let self = self, let connection = self.connection else { return }
            // Send empty keepalive packet
            let keepalive = Data([0xFF])
            connection.send(content: keepalive, completion: .contentProcessed { _ in })
        }
    }
    
    private func setupConnection(_ connection: NWConnection) {
        connection.start(queue: .main)
        
        connection.stateUpdateHandler = { [weak self] state in
            switch state {
            case .ready:
                print("Client connected")
            case .failed(let error):
                print("Connection failed: \(error)")
                // Try to reconnect
                DispatchQueue.main.asyncAfter(deadline: .now() + 2.0) {
                    self?.connection?.restart()
                }
            default:
                break
            }
        }
    }
    
    func updateSettings(fps: Int, quality: CGFloat) {
        self.currentFPS = fps
        self.currentQuality = quality
    }
    
    func sendFrame(_ sampleBuffer: CMSampleBuffer) {
        guard let connection = connection,
              let imageBuffer = CMSampleBufferGetImageBuffer(sampleBuffer) else { return }
        
        // FPS throttling
        let now = Date()
        let frameInterval = 1.0 / Double(currentFPS)
        if now.timeIntervalSince(lastFrameTime) < frameInterval {
            return
        }
        lastFrameTime = now
        
        // Convert to JPEG and send
        let ciImage = CIImage(cvPixelBuffer: imageBuffer)
        let context = CIContext()
        
        guard let cgImage = context.createCGImage(ciImage, from: ciImage.extent) else { return }
        let uiImage = UIImage(cgImage: cgImage)
        
        guard let jpegData = uiImage.jpegData(compressionQuality: currentQuality) else { return }
        
        // Send frame size first
        var frameSize = UInt32(jpegData.count).bigEndian
        let sizeData = Data(bytes: &frameSize, count: MemoryLayout<UInt32>.size)
        
        connection.send(content: sizeData, completion: .contentProcessed { _ in
            connection.send(content: jpegData, completion: .contentProcessed { _ in })
        })
    }
}
