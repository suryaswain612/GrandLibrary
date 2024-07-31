import { Toaster } from 'react-hot-toast';
import { Provider } from 'react-redux'
import { RouterProvider } from 'react-router-dom'
import { store } from './store'
import { router } from './routes'
import { ErrorBoundary } from './components/common/ErrorBoundary';

function App() {
  return (
    <Provider store={store}>
      <ErrorBoundary>
        <div className="min-h-screen bg-library-background dark:bg-library-dark-background transition-colors">
          <RouterProvider router={router} />
          <Toaster position="top-center" />
        </div>
      </ErrorBoundary>
    </Provider>
  );
}

export default App;
