import 'package:dio/dio.dart';

import '../storage/secure_storage.dart';

class ApiClientFactory {
  ApiClientFactory({required this.secureStorage, this.baseUrl = 'http://localhost:5000'});

  final SecureStorage secureStorage;
  final String baseUrl;

  Dio create() {
    final dio = Dio(BaseOptions(baseUrl: baseUrl));

    dio.interceptors.add(
      InterceptorsWrapper(
        onRequest: (options, handler) async {
          final token = await secureStorage.readAccessToken();
          if (token != null) {
            options.headers['Authorization'] = 'Bearer $token';
          }
          handler.next(options);
        },
      ),
    );

    return dio;
  }
}
