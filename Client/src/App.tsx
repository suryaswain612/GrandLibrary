import React from 'react';
import { Toaster } from 'react-hot-toast';
import { Provider } from 'react-redux'
import { RouterProvider } from 'react-router-dom'
import { store } from './store'
import { router } from './routes'

const App: React.FC = () => {
  return (
    <Provider store={store}>
      <div className="min-h-screen bg-library-background dark:bg-library-dark-background transition-colors">
        <RouterProvider router={router} />
        <Toaster position="top-right" />
      </div>
    </Provider>
  )
}

export default App
