
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

000000000071076e <.data+0x31076e>:
  71076e:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710771:	48 98                	cdqe
  710773:	48 c1 e0 03          	shl    rax,0x3
  710777:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  71077e:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  710781:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  710784:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710787:	48 98                	cdqe
  710789:	48 c1 e0 03          	shl    rax,0x3
  71078d:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710794:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710797:	0f bf d0             	movsx  edx,ax
  71079a:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7107a1:	48 63 d2             	movsxd rdx,edx
  7107a4:	48 83 c2 01          	add    rdx,0x1
  7107a8:	48 c1 e2 04          	shl    rdx,0x4
  7107ac:	48 01 d0             	add    rax,rdx
  7107af:	48 83 c0 08          	add    rax,0x8
  7107b3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7107b6:	83 e0 01             	and    eax,0x1
  7107b9:	84 c0                	test   al,al
  7107bb:	74 7b                	je     0x710838
  7107bd:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7107c0:	48 98                	cdqe
  7107c2:	48 c1 e0 03          	shl    rax,0x3
  7107c6:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7107cd:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7107d0:	0f bf d0             	movsx  edx,ax
  7107d3:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7107da:	48 63 d2             	movsxd rdx,edx
  7107dd:	48 83 c2 01          	add    rdx,0x1
  7107e1:	48 c1 e2 04          	shl    rdx,0x4
  7107e5:	48 01 d0             	add    rax,rdx
  7107e8:	48 83 c0 10          	add    rax,0x10
  7107ec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7107ef:	48 03 85 58 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7a8]
  7107f6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7107f9:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7107fc:	48 98                	cdqe
  7107fe:	48 c1 e0 03          	shl    rax,0x3
  710802:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710809:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71080c:	0f bf c8             	movsx  ecx,ax
  71080f:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710816:	48 63 c9             	movsxd rcx,ecx
  710819:	48 83 c1 01          	add    rcx,0x1
  71081d:	48 c1 e1 04          	shl    rcx,0x4
  710821:	48 01 c8             	add    rax,rcx
  710824:	48 83 c0 08          	add    rax,0x8
  710828:	48 8b 00             	mov    rax,QWORD PTR [rax]
  71082b:	48 83 e8 01          	sub    rax,0x1
  71082f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  710833:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710836:	eb 32                	jmp    0x71086a
  710838:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  71083b:	48 98                	cdqe
  71083d:	48 c1 e0 03          	shl    rax,0x3
  710841:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710848:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71084b:	0f bf d0             	movsx  edx,ax
  71084e:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710855:	48 63 d2             	movsxd rdx,edx
  710858:	48 83 c2 01          	add    rdx,0x1
  71085c:	48 c1 e2 04          	shl    rdx,0x4
  710860:	48 01 d0             	add    rax,rdx
  710863:	48 83 c0 08          	add    rax,0x8
  710867:	48 8b 00             	mov    rax,QWORD PTR [rax]
  71086a:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  71086d:	48 63 d2             	movsxd rdx,edx
  710870:	48 c1 e2 03          	shl    rdx,0x3
  710874:	48 03 95 48 f8 ff ff 	add    rdx,QWORD PTR [rbp-0x7b8]
  71087b:	0f b7 12             	movzx  edx,WORD PTR [rdx]
  71087e:	0f bf ca             	movsx  ecx,dx
  710881:	48 8b 95 58 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x7a8]
  710888:	48 63 c9             	movsxd rcx,ecx
  71088b:	48 83 c1 01          	add    rcx,0x1
  71088f:	48 c1 e1 04          	shl    rcx,0x4
  710893:	48 01 ca             	add    rdx,rcx
  710896:	48 83 c2 10          	add    rdx,0x10
  71089a:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  71089d:	48 89 d3             	mov    rbx,rdx
  7108a0:	48 03 9d 58 f8 ff ff 	add    rbx,QWORD PTR [rbp-0x7a8]
  7108a7:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7108ab:	8b 75 9c             	mov    esi,DWORD PTR [rbp-0x64]
  7108ae:	b9 00 00 00 00       	mov    ecx,0x0
  7108b3:	48 89 df             	mov    rdi,rbx
  7108b6:	ff d0                	call   rax
