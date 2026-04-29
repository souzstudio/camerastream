import Foundation
import Network
import AVFoundation
import CoreImage
import UIKit

class NetworkManager {
    private var listener: NWListener?
    private var connection: NWConnection?
    private let port: NWEndpoint.Port = 8888
    
    func startServer(type: ConnectionType) {
        let parameters = NWParameters.tcp
        parameters.allowLocalEndpointReuse = true
        
        do {
            listener = try NWListener(using: parameters, on: port)
            
            listener?.newConnectionHandler = { [weak self] newConnection in
                self?.connection = newConnection
                self?.setupConnection(newConnection)
            }
            
            listener?.start(queue: .main)
            print("Server started on port \(port)")
        } catch {
            print("Failed to start server: \(error)")
        }
    }
    
    func stopServer() {
        connection?.cancel()
        listener?.cancel()
        connection = nil
        listener = nil
    }
    
    private func setupConnection(_ connection: NWConnection) {
        connection.start(queue: .main)
        
        connection.stateUpdateHandler = { state in
            switch state {
            case .ready:
                print("Client connected")
            case .failed(let error):
                print("Connection failed: \(error)")
            default:
                break
            }
        }
    }
    
    func sendFrame(_ sampleBuffer: CMSampleBuffer) {
        guard let connection = connection,
              let imageBuffer = CMSampleBufferGetImageBuffer(sampleBuffer) else { return }
        
        // Convert to JPEG and send
        let ciImage = CIImage(cvPixelBuffer: imageBuffer)
        let context = CIContext()
        
        guard let cgImage = context.createCGImage(ciImage, from: ciImage.extent) else { return }
        let uiImage = UIImage(cgImage: cgImage)
        
        guard let jpegData = uiImage.jpegData(compressionQuality: 0.8) else { return }
        
        // Send frame size first
        var frameSize = UInt32(jpegData.count).bigEndian
        let sizeData = Data(bytes: &frameSize, count: MemoryLayout<UInt32>.size)
        
        connection.send(content: sizeData, completion: .contentProcessed { _ in
            connection.send(content: jpegData, completion: .contentProcessed { _ in })
        })
    }
}
