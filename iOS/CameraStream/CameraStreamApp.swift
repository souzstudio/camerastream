import SwiftUI
import UIKit

@main
struct CameraStreamApp: App {
    @UIApplicationDelegateAdaptor(AppDelegate.self) var appDelegate
    
    var body: some Scene {
        WindowGroup {
            ContentView()
        }
    }
}

class AppDelegate: NSObject, UIApplicationDelegate {
    func application(_ application: UIApplication, didFinishLaunchingWithOptions launchOptions: [UIApplication.LaunchOptionsKey : Any]? = nil) -> Bool {
        // Disable screen auto-lock
        UIApplication.shared.isIdleTimerDisabled = true
        return true
    }
    
    func applicationWillTerminate(_ application: UIApplication) {
        // Re-enable screen auto-lock when app closes
        UIApplication.shared.isIdleTimerDisabled = false
    }
}
