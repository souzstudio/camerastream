import Foundation
import ReplayKit
import Network

class ScreenStreamManager: NSObject, ObservableObject {
    @Published var isStreaming = false
    @Published var errorMessage: String?
    @Published var connectedIP = ""
    
    private var connection: NWConnection?
    private let recorder = RPScreenRecorder.shared()
    
    func startStreaming(ip: String, port: String) {
        guard let portNum = UInt16(port) else {
            errorMessage = "Неверный порт"
            return
        }
        
        connectedIP = "\(ip):\(port)"
        
        let host = NWEndpoint.Host(ip)
        let port = NWEndpoint.Port(rawValue: portNum)!
        
        connection = NWConnection(host: host, port: port, using: .tcp)
        
        connection?.stateUpdateHandler = { [weak self] state in
            DispatchQueue.main.async {
                switch state {
                case .ready:
                    self?.startCapture()
                case .failed(let error):
                    self?.errorMessage = "Ошибка подключения: \(error.localizedDescription)"
                    self?.isStreaming = false
                default:
                    break
                }
            }
        }
        
        connection?.start(queue: .global())
    }
    
    private func startCapture() {
        recorder.startCapture(handler: { [weak self] sampleBuffer, bufferType, error in
            guard error == nil else {
                DispatchQueue.main.async {
                    self?.errorMessage = "Ошибка захвата: \(error!.localizedDescription)"
                }
                return
            }
            
            if bufferType == .video {
                self?.sendFrame(sampleBuffer)
            }
        }) { [weak self] error in
            DispatchQueue.main.async {
                if let error = error {
                    self?.errorMessage = "Не удалось начать захват: \(error.localizedDescription)"
                } else {
                    self?.isStreaming = true
                    self?.errorMessage = nil
                }
            }
        }
    }
    
    private func sendFrame(_ sampleBuffer: CMSampleBuffer) {
        guard let imageBuffer = CMSampleBufferGetImageBuffer(sampleBuffer) else { return }
        
        CVPixelBufferLockBaseAddress(imageBuffer, .readOnly)
        defer { CVPixelBufferUnlockBaseAddress(imageBuffer, .readOnly) }
        
        let width = CVPixelBufferGetWidth(imageBuffer)
        let height = CVPixelBufferGetHeight(imageBuffer)
        let bytesPerRow = CVPixelBufferGetBytesPerRow(imageBuffer)
        
        guard let baseAddress = CVPixelBufferGetBaseAddress(imageBuffer) else { return }
        
        var header = Data()
        withUnsafeBytes(of: UInt32(width).bigEndian) { header.append(contentsOf: $0) }
        withUnsafeBytes(of: UInt32(height).bigEndian) { header.append(contentsOf: $0) }
        withUnsafeBytes(of: UInt32(bytesPerRow).bigEndian) { header.append(contentsOf: $0) }
        
        let dataSize = bytesPerRow * height
        let frameData = Data(bytes: baseAddress, count: dataSize)
        
        connection?.send(content: header + frameData, completion: .contentProcessed({ _ in }))
    }
    
    func stopStreaming() {
        recorder.stopCapture { [weak self] error in
            DispatchQueue.main.async {
                self?.isStreaming = false
                self?.connection?.cancel()
                self?.connection = nil
            }
        }
    }
}
