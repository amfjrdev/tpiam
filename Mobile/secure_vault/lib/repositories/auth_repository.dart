import 'package:dio/dio.dart';
import '../core/app_config.dart';

class AuthRepository {
  final Dio _dio = Dio(BaseOptions(baseUrl: AppConfig.baseUrl));

  Future<int> login(String email, String password) async {
    final response = await _dio.post('/api/auth/login', data: {
      'email': email,
      'password': password,
    });
    return response.data['userId'];
  }
}
