import Foundation
import AVFoundation
import Combine

enum ConnectionType {
    case usb
    case wifi
}

class StreamManager: NSObject, ObservableObject {
    @Published var isConnected = false
    @Published var isStreaming = false
    @Published var connectionType: ConnectionType = .wifi
    
    private var captureSession: AVCaptureSession?
    private var videoOutput: AVCaptureVideoDataOutput?
    private var networkManager: NetworkManager?
    
    override init() {
        super.init()
        setupCamera()
        networkManager = NetworkManager()
    }
    
    func setupCamera() {
        captureSession = AVCaptureSession()
        captureSession?.sessionPreset = .high
        
        guard let camera = AVCaptureDevice.default(.builtInWideAngleCamera, for: .video, position: .back),
              let input = try? AVCaptureDeviceInput(device: camera),
              let session = captureSession else { return }
        
        if session.canAddInput(input) {
            session.addInput(input)
        }
        
        videoOutput = AVCaptureVideoDataOutput()
        videoOutput?.setSampleBufferDelegate(self, queue: DispatchQueue(label: "videoQueue"))
        
        if let output = videoOutput, session.canAddOutput(output) {
            session.addOutput(output)
        }
    }
    
    func toggleStreaming(serverIP: String) {
        if isStreaming {
            stopStreaming()
        } else {
            startStreaming(serverIP: serverIP)
        }
    }
    
    func startStreaming(serverIP: String) {
        captureSession?.startRunning()
        networkManager?.startClient(serverIP: serverIP)
        isStreaming = true
        isConnected = true
    }
    
    func stopStreaming() {
        captureSession?.stopRunning()
        networkManager?.stopServer()
        isStreaming = false
        isConnected = false
    }
    
    func getCaptureSession() -> AVCaptureSession? {
        return captureSession
    }
}

extension StreamManager: AVCaptureVideoDataOutputSampleBufferDelegate {
    func captureOutput(_ output: AVCaptureOutput, didOutput sampleBuffer: CMSampleBuffer, from connection: AVCaptureConnection) {
        // Encode and send frame to desktop app
        networkManager?.sendFrame(sampleBuffer)
    }
}
