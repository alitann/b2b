import 'package:equatable/equatable.dart';

class PortalUser extends Equatable {
  const PortalUser({required this.id, required this.displayName, required this.mfaRequired});

  final String id;
  final String displayName;
  final bool mfaRequired;

  @override
  List<Object?> get props => [id, displayName, mfaRequired];
}
