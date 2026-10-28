
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004c77e8:
  4c77e8:	55                   	push   rbp
  4c77e9:	48 89 e5             	mov    rbp,rsp
  4c77ec:	41 54                	push   r12
  4c77ee:	53                   	push   rbx
  4c77ef:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  4c77f6:	48 89 bd 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdi
  4c77fd:	48 8d 15 9c 9c e9 00 	lea    rdx,[rip+0xe99c9c]        # 13614a0
  4c7804:	48 8d 35 ae 9c e9 00 	lea    rsi,[rip+0xe99cae]        # 13614b9
  4c780b:	48 8b 05 9e 57 9c 01 	mov    rax,QWORD PTR [rip+0x19c579e]        # 1e8cfb0
  4c7812:	48 89 c7             	mov    rdi,rax
  4c7815:	e8 d2 f6 12 00       	call   5f6eec
  4c781a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7821:	48 89 c7             	mov    rdi,rax
  4c7824:	e8 67 66 00 00       	call   4cde90
  4c7829:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7830:	48 05 c8 6f 12 00    	add    rax,0x126fc8
  4c7836:	48 89 c7             	mov    rdi,rax
  4c7839:	e8 ac b9 61 00       	call   ae31ea
  4c783e:	85 c0                	test   eax,eax
  4c7840:	0f 94 c0             	sete   al
  4c7843:	84 c0                	test   al,al
  4c7845:	74 0c                	je     4c7853
  4c7847:	48 8d 3d 7e 9c e9 00 	lea    rdi,[rip+0xe99c7e]        # 13614cc
  4c784e:	e8 15 47 f8 ff       	call   44bf68
  4c7853:	48 8b 05 f6 45 9c 01 	mov    rax,QWORD PTR [rip+0x19c45f6]        # 1e8be50
  4c785a:	48 89 c7             	mov    rdi,rax
  4c785d:	e8 fa dc 43 00       	call   90555c
  4c7862:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7869:	ba 01 00 00 00       	mov    edx,0x1
  4c786e:	be 08 00 00 00       	mov    esi,0x8
  4c7873:	48 89 c7             	mov    rdi,rax
  4c7876:	e8 97 2f 00 00       	call   4ca812
  4c787b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7882:	ba 01 00 00 00       	mov    edx,0x1
  4c7887:	be 10 00 00 00       	mov    esi,0x10
  4c788c:	48 89 c7             	mov    rdi,rax
  4c788f:	e8 7e 2f 00 00       	call   4ca812
  4c7894:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c789b:	48 89 c7             	mov    rdi,rax
  4c789e:	e8 89 60 00 00       	call   4cd92c
  4c78a3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c78aa:	48 89 c7             	mov    rdi,rax
  4c78ad:	e8 fa 62 00 00       	call   4cdbac
  4c78b2:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c78b6:	48 89 c7             	mov    rdi,rax
  4c78b9:	e8 40 32 ff ff       	call   4baafe
  4c78be:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c78c2:	48 89 c7             	mov    rdi,rax
  4c78c5:	e8 08 40 f9 ff       	call   45b8d2
  4c78ca:	ba 00 00 00 00       	mov    edx,0x0
  4c78cf:	be 00 00 00 00       	mov    esi,0x0
  4c78d4:	48 8d 3d 0d 9c e9 00 	lea    rdi,[rip+0xe99c0d]        # 13614e8
  4c78db:	e8 48 f2 a8 00       	call   f56b28
  4c78e0:	48 89 c2             	mov    rdx,rax
  4c78e3:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c78e7:	48 89 d6             	mov    rsi,rdx
  4c78ea:	48 89 c7             	mov    rdi,rax
  4c78ed:	e8 10 40 f9 ff       	call   45b902
  4c78f2:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c78f6:	48 89 c7             	mov    rdi,rax
  4c78f9:	e8 34 40 f9 ff       	call   45b932
  4c78fe:	84 c0                	test   al,al
  4c7900:	0f 84 55 05 00 00    	je     4c7e5b
  4c7906:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c790a:	48 89 c7             	mov    rdi,rax
  4c790d:	e8 38 40 f9 ff       	call   45b94a
  4c7912:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7915:	48 83 c2 50          	add    rdx,0x50
  4c7919:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c791c:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7923:	48 81 c2 c8 39 06 00 	add    rdx,0x639c8
  4c792a:	49 89 d0             	mov    r8,rdx
  4c792d:	b9 08 00 00 00       	mov    ecx,0x8
  4c7932:	48 8d 15 d3 9b e9 00 	lea    rdx,[rip+0xe99bd3]        # 136150c
  4c7939:	48 8d 35 d1 9b e9 00 	lea    rsi,[rip+0xe99bd1]        # 1361511
  4c7940:	48 89 c7             	mov    rdi,rax
  4c7943:	ff d3                	call   rbx
  4c7945:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7949:	48 89 c7             	mov    rdi,rax
  4c794c:	e8 f9 3f f9 ff       	call   45b94a
  4c7951:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7954:	48 83 c2 50          	add    rdx,0x50
  4c7958:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c795b:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7962:	48 81 c2 cc 39 06 00 	add    rdx,0x639cc
  4c7969:	49 89 d0             	mov    r8,rdx
  4c796c:	b9 08 00 00 00       	mov    ecx,0x8
  4c7971:	48 8d 15 9e 9b e9 00 	lea    rdx,[rip+0xe99b9e]        # 1361516
  4c7978:	48 8d 35 92 9b e9 00 	lea    rsi,[rip+0xe99b92]        # 1361511
  4c797f:	48 89 c7             	mov    rdi,rax
  4c7982:	ff d3                	call   rbx
  4c7984:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7988:	48 89 c7             	mov    rdi,rax
  4c798b:	e8 ba 3f f9 ff       	call   45b94a
  4c7990:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7993:	48 83 c2 50          	add    rdx,0x50
  4c7997:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c799a:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c79a1:	48 81 c2 dc 39 06 00 	add    rdx,0x639dc
  4c79a8:	49 89 d0             	mov    r8,rdx
  4c79ab:	b9 0a 00 00 00       	mov    ecx,0xa
  4c79b0:	48 8d 15 63 9b e9 00 	lea    rdx,[rip+0xe99b63]        # 136151a
  4c79b7:	48 8d 35 53 9b e9 00 	lea    rsi,[rip+0xe99b53]        # 1361511
  4c79be:	48 89 c7             	mov    rdi,rax
  4c79c1:	ff d3                	call   rbx
  4c79c3:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c79c7:	48 89 c7             	mov    rdi,rax
  4c79ca:	e8 7b 3f f9 ff       	call   45b94a
  4c79cf:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c79d2:	48 83 c2 50          	add    rdx,0x50
  4c79d6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c79d9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c79e0:	48 81 c2 e0 39 06 00 	add    rdx,0x639e0
  4c79e7:	49 89 d0             	mov    r8,rdx
  4c79ea:	b9 64 00 00 00       	mov    ecx,0x64
  4c79ef:	48 8d 15 27 9b e9 00 	lea    rdx,[rip+0xe99b27]        # 136151d
  4c79f6:	48 8d 35 20 9b e9 00 	lea    rsi,[rip+0xe99b20]        # 136151d
  4c79fd:	48 89 c7             	mov    rdi,rax
  4c7a00:	ff d3                	call   rbx
  4c7a02:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7a06:	48 89 c7             	mov    rdi,rax
  4c7a09:	e8 3c 3f f9 ff       	call   45b94a
  4c7a0e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7a11:	48 83 c2 50          	add    rdx,0x50
  4c7a15:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7a18:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7a1f:	48 81 c2 e4 39 06 00 	add    rdx,0x639e4
  4c7a26:	49 89 d0             	mov    r8,rdx
  4c7a29:	b9 01 00 00 00       	mov    ecx,0x1
  4c7a2e:	48 8d 15 f3 9a e9 00 	lea    rdx,[rip+0xe99af3]        # 1361528
  4c7a35:	48 8d 35 e1 9a e9 00 	lea    rsi,[rip+0xe99ae1]        # 136151d
  4c7a3c:	48 89 c7             	mov    rdi,rax
  4c7a3f:	ff d3                	call   rbx
  4c7a41:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7a45:	48 89 c7             	mov    rdi,rax
  4c7a48:	e8 fd 3e f9 ff       	call   45b94a
  4c7a4d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7a50:	48 83 c2 50          	add    rdx,0x50
  4c7a54:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7a57:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7a5e:	48 81 c2 48 6f 12 00 	add    rdx,0x126f48
  4c7a65:	49 89 d0             	mov    r8,rdx
  4c7a68:	b9 0e 01 00 00       	mov    ecx,0x10e
  4c7a6d:	48 8d 15 bc 9a e9 00 	lea    rdx,[rip+0xe99abc]        # 1361530
  4c7a74:	48 8d 35 96 9a e9 00 	lea    rsi,[rip+0xe99a96]        # 1361511
  4c7a7b:	48 89 c7             	mov    rdi,rax
  4c7a7e:	ff d3                	call   rbx
  4c7a80:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7a84:	48 89 c7             	mov    rdi,rax
  4c7a87:	e8 be 3e f9 ff       	call   45b94a
  4c7a8c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7a8f:	48 83 c2 50          	add    rdx,0x50
  4c7a93:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7a96:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7a9d:	48 81 c2 d8 39 06 00 	add    rdx,0x639d8
  4c7aa4:	49 89 d0             	mov    r8,rdx
  4c7aa7:	b9 00 00 00 00       	mov    ecx,0x0
  4c7aac:	48 8d 15 87 9a e9 00 	lea    rdx,[rip+0xe99a87]        # 136153a
  4c7ab3:	48 8d 35 63 9a e9 00 	lea    rsi,[rip+0xe99a63]        # 136151d
  4c7aba:	48 89 c7             	mov    rdi,rax
  4c7abd:	ff d3                	call   rbx
  4c7abf:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7ac6:	8b 80 d8 39 06 00    	mov    eax,DWORD PTR [rax+0x639d8]
  4c7acc:	85 c0                	test   eax,eax
  4c7ace:	0f 8e d5 00 00 00    	jle    4c7ba9
  4c7ad4:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7adb:	8b 80 d8 39 06 00    	mov    eax,DWORD PTR [rax+0x639d8]
  4c7ae1:	48 98                	cdqe
  4c7ae3:	48 c1 e0 02          	shl    rax,0x2
  4c7ae7:	48 89 c7             	mov    rdi,rax
  4c7aea:	e8 11 d5 e8 00       	call   1355000
  4c7aef:	48 89 c2             	mov    rdx,rax
  4c7af2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7af9:	48 89 90 d0 39 06 00 	mov    QWORD PTR [rax+0x639d0],rdx
  4c7b00:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7b07:	48 8b 80 d0 39 06 00 	mov    rax,QWORD PTR [rax+0x639d0]
  4c7b0e:	48 85 c0             	test   rax,rax
  4c7b11:	0f 84 a4 00 00 00    	je     4c7bbb
  4c7b17:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  4c7b1e:	eb 6c                	jmp    4c7b8c
  4c7b20:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4c7b23:	8d 50 01             	lea    edx,[rax+0x1]
  4c7b26:	48 8d 45 90          	lea    rax,[rbp-0x70]
  4c7b2a:	48 8d 35 14 9a e9 00 	lea    rsi,[rip+0xe99a14]        # 1361545
  4c7b31:	48 89 c7             	mov    rdi,rax
  4c7b34:	b8 00 00 00 00       	mov    eax,0x0
  4c7b39:	e8 7a 44 f8 ff       	call   44bfb8
  4c7b3e:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7b42:	48 89 c7             	mov    rdi,rax
  4c7b45:	e8 00 3e f9 ff       	call   45b94a
  4c7b4a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7b4d:	48 83 c2 50          	add    rdx,0x50
  4c7b51:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7b54:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7b5b:	48 8b 92 d0 39 06 00 	mov    rdx,QWORD PTR [rdx+0x639d0]
  4c7b62:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  4c7b65:	48 63 c9             	movsxd rcx,ecx
  4c7b68:	48 c1 e1 02          	shl    rcx,0x2
  4c7b6c:	48 8d 0c 0a          	lea    rcx,[rdx+rcx*1]
  4c7b70:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  4c7b74:	49 89 c8             	mov    r8,rcx
  4c7b77:	b9 00 00 00 00       	mov    ecx,0x0
  4c7b7c:	48 8d 35 9a 99 e9 00 	lea    rsi,[rip+0xe9999a]        # 136151d
  4c7b83:	48 89 c7             	mov    rdi,rax
  4c7b86:	ff d3                	call   rbx
  4c7b88:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  4c7b8c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7b93:	8b 80 d8 39 06 00    	mov    eax,DWORD PTR [rax+0x639d8]
  4c7b99:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  4c7b9c:	0f 9f c0             	setg   al
  4c7b9f:	84 c0                	test   al,al
  4c7ba1:	0f 85 79 ff ff ff    	jne    4c7b20
  4c7ba7:	eb 12                	jmp    4c7bbb
  4c7ba9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7bb0:	48 c7 80 d0 39 06 00 	mov    QWORD PTR [rax+0x639d0],0x0
  4c7bb7:	00 00 00 00 
  4c7bbb:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7bbf:	48 89 c7             	mov    rdi,rax
  4c7bc2:	e8 83 3d f9 ff       	call   45b94a
  4c7bc7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7bca:	48 83 c2 50          	add    rdx,0x50
  4c7bce:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7bd1:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7bd8:	48 81 c2 2c 6f 12 00 	add    rdx,0x126f2c
  4c7bdf:	49 89 d0             	mov    r8,rdx
  4c7be2:	b9 00 00 00 00       	mov    ecx,0x0
  4c7be7:	48 8d 15 5f 99 e9 00 	lea    rdx,[rip+0xe9995f]        # 136154d
  4c7bee:	48 8d 35 61 99 e9 00 	lea    rsi,[rip+0xe99961]        # 1361556
  4c7bf5:	48 89 c7             	mov    rdi,rax
  4c7bf8:	ff d3                	call   rbx
  4c7bfa:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7bfe:	48 89 c7             	mov    rdi,rax
  4c7c01:	e8 44 3d f9 ff       	call   45b94a
  4c7c06:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7c09:	48 83 c2 50          	add    rdx,0x50
  4c7c0d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7c10:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7c17:	48 81 c2 30 6f 12 00 	add    rdx,0x126f30
  4c7c1e:	49 89 d0             	mov    r8,rdx
  4c7c21:	b9 00 00 00 00       	mov    ecx,0x0
  4c7c26:	48 8d 15 2f 99 e9 00 	lea    rdx,[rip+0xe9992f]        # 136155c
  4c7c2d:	48 8d 35 22 99 e9 00 	lea    rsi,[rip+0xe99922]        # 1361556
  4c7c34:	48 89 c7             	mov    rdi,rax
  4c7c37:	ff d3                	call   rbx
  4c7c39:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7c3d:	48 89 c7             	mov    rdi,rax
  4c7c40:	e8 05 3d f9 ff       	call   45b94a
  4c7c45:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7c48:	48 83 c2 50          	add    rdx,0x50
  4c7c4c:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7c4f:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7c56:	48 81 c2 34 6f 12 00 	add    rdx,0x126f34
  4c7c5d:	49 89 d0             	mov    r8,rdx
  4c7c60:	b9 00 00 00 00       	mov    ecx,0x0
  4c7c65:	48 8d 15 fd 98 e9 00 	lea    rdx,[rip+0xe998fd]        # 1361569
  4c7c6c:	48 8d 35 e3 98 e9 00 	lea    rsi,[rip+0xe998e3]        # 1361556
  4c7c73:	48 89 c7             	mov    rdi,rax
  4c7c76:	ff d3                	call   rbx
  4c7c78:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7c7c:	48 89 c7             	mov    rdi,rax
  4c7c7f:	e8 c6 3c f9 ff       	call   45b94a
  4c7c84:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7c87:	48 83 c2 50          	add    rdx,0x50
  4c7c8b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7c8e:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7c95:	48 81 c2 38 6f 12 00 	add    rdx,0x126f38
  4c7c9c:	49 89 d0             	mov    r8,rdx
  4c7c9f:	b9 00 00 00 00       	mov    ecx,0x0
  4c7ca4:	48 8d 15 cf 98 e9 00 	lea    rdx,[rip+0xe998cf]        # 136157a
  4c7cab:	48 8d 35 a4 98 e9 00 	lea    rsi,[rip+0xe998a4]        # 1361556
  4c7cb2:	48 89 c7             	mov    rdi,rax
  4c7cb5:	ff d3                	call   rbx
  4c7cb7:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7cbb:	48 89 c7             	mov    rdi,rax
  4c7cbe:	e8 87 3c f9 ff       	call   45b94a
  4c7cc3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7cc6:	48 83 c2 50          	add    rdx,0x50
  4c7cca:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7ccd:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7cd4:	48 81 c2 3c 6f 12 00 	add    rdx,0x126f3c
  4c7cdb:	49 89 d0             	mov    r8,rdx
  4c7cde:	b9 00 00 00 00       	mov    ecx,0x0
  4c7ce3:	48 8d 15 a5 98 e9 00 	lea    rdx,[rip+0xe998a5]        # 136158f
  4c7cea:	48 8d 35 65 98 e9 00 	lea    rsi,[rip+0xe99865]        # 1361556
  4c7cf1:	48 89 c7             	mov    rdi,rax
  4c7cf4:	ff d3                	call   rbx
  4c7cf6:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7cfa:	48 89 c7             	mov    rdi,rax
  4c7cfd:	e8 48 3c f9 ff       	call   45b94a
  4c7d02:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7d05:	48 83 c2 50          	add    rdx,0x50
  4c7d09:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7d0c:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7d13:	48 81 c2 40 6f 12 00 	add    rdx,0x126f40
  4c7d1a:	49 89 d0             	mov    r8,rdx
  4c7d1d:	b9 00 00 00 00       	mov    ecx,0x0
  4c7d22:	48 8d 15 70 98 e9 00 	lea    rdx,[rip+0xe99870]        # 1361599
  4c7d29:	48 8d 35 26 98 e9 00 	lea    rsi,[rip+0xe99826]        # 1361556
  4c7d30:	48 89 c7             	mov    rdi,rax
  4c7d33:	ff d3                	call   rbx
  4c7d35:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7d39:	48 89 c7             	mov    rdi,rax
  4c7d3c:	e8 09 3c f9 ff       	call   45b94a
  4c7d41:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7d44:	48 83 c2 50          	add    rdx,0x50
  4c7d48:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7d4b:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7d52:	48 81 c2 44 6f 12 00 	add    rdx,0x126f44
  4c7d59:	49 89 d0             	mov    r8,rdx
  4c7d5c:	b9 0a 00 00 00       	mov    ecx,0xa
  4c7d61:	48 8d 15 42 98 e9 00 	lea    rdx,[rip+0xe99842]        # 13615aa
  4c7d68:	48 8d 35 e7 97 e9 00 	lea    rsi,[rip+0xe997e7]        # 1361556
  4c7d6f:	48 89 c7             	mov    rdi,rax
  4c7d72:	ff d3                	call   rbx
  4c7d74:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7d78:	48 89 c7             	mov    rdi,rax
  4c7d7b:	e8 ca 3b f9 ff       	call   45b94a
  4c7d80:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7d83:	48 83 c2 50          	add    rdx,0x50
  4c7d87:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7d8a:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7d91:	48 81 c2 4c 6f 12 00 	add    rdx,0x126f4c
  4c7d98:	49 89 d0             	mov    r8,rdx
  4c7d9b:	b9 80 51 01 00       	mov    ecx,0x15180
  4c7da0:	48 8d 15 13 98 e9 00 	lea    rdx,[rip+0xe99813]        # 13615ba
  4c7da7:	48 8d 35 63 97 e9 00 	lea    rsi,[rip+0xe99763]        # 1361511
  4c7dae:	48 89 c7             	mov    rdi,rax
  4c7db1:	ff d3                	call   rbx
  4c7db3:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7db7:	48 89 c7             	mov    rdi,rax
  4c7dba:	e8 8b 3b f9 ff       	call   45b94a
  4c7dbf:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7dc2:	48 83 c2 50          	add    rdx,0x50
  4c7dc6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7dc9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7dd0:	48 81 c2 28 6f 12 00 	add    rdx,0x126f28
  4c7dd7:	49 89 d0             	mov    r8,rdx
  4c7dda:	b9 b4 00 00 00       	mov    ecx,0xb4
  4c7ddf:	48 8d 15 e5 97 e9 00 	lea    rdx,[rip+0xe997e5]        # 13615cb
  4c7de6:	48 8d 35 e3 97 e9 00 	lea    rsi,[rip+0xe997e3]        # 13615d0
  4c7ded:	48 89 c7             	mov    rdi,rax
  4c7df0:	ff d3                	call   rbx
  4c7df2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7df9:	8b 90 28 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f28]
  4c7dff:	48 8b 05 c2 66 9c 01 	mov    rax,QWORD PTR [rip+0x19c66c2]        # 1e8e4c8
  4c7e06:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  4c7e0c:	0f af d0             	imul   edx,eax
  4c7e0f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7e16:	89 90 28 6f 12 00    	mov    DWORD PTR [rax+0x126f28],edx
  4c7e1c:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c7e20:	48 89 c7             	mov    rdi,rax
  4c7e23:	e8 22 3b f9 ff       	call   45b94a
  4c7e28:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7e2b:	48 83 c2 50          	add    rdx,0x50
  4c7e2f:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7e32:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c7e39:	48 81 c2 50 6f 12 00 	add    rdx,0x126f50
  4c7e40:	49 89 d0             	mov    r8,rdx
  4c7e43:	b9 e8 03 00 00       	mov    ecx,0x3e8
  4c7e48:	48 8d 15 89 97 e9 00 	lea    rdx,[rip+0xe99789]        # 13615d8
  4c7e4f:	48 8d 35 a4 97 e9 00 	lea    rsi,[rip+0xe997a4]        # 13615fa
  4c7e56:	48 89 c7             	mov    rdi,rax
  4c7e59:	ff d3                	call   rbx
  4c7e5b:	ba 00 00 00 00       	mov    edx,0x0
  4c7e60:	be 00 00 00 00       	mov    esi,0x0
  4c7e65:	48 8d 3d 94 97 e9 00 	lea    rdi,[rip+0xe99794]        # 1361600
  4c7e6c:	e8 63 22 a9 00       	call   f5a0d4
  4c7e71:	48 89 c2             	mov    rdx,rax
  4c7e74:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c7e78:	48 89 d6             	mov    rsi,rdx
  4c7e7b:	48 89 c7             	mov    rdi,rax
  4c7e7e:	e8 4b 2c ff ff       	call   4baace
  4c7e83:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c7e87:	48 89 c7             	mov    rdi,rax
  4c7e8a:	e8 9f 2c ff ff       	call   4bab2e
  4c7e8f:	84 c0                	test   al,al
  4c7e91:	0f 84 d9 00 00 00    	je     4c7f70
  4c7e97:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  4c7e9e:	e9 be 00 00 00       	jmp    4c7f61
  4c7ea3:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c7ea7:	48 89 c7             	mov    rdi,rax
  4c7eaa:	e8 97 2c ff ff       	call   4bab46
  4c7eaf:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7eb2:	48 83 c2 50          	add    rdx,0x50
  4c7eb6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7eb9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4c7ebc:	8d 72 02             	lea    esi,[rdx+0x2]
  4c7ebf:	48 8d 55 88          	lea    rdx,[rbp-0x78]
  4c7ec3:	49 89 d0             	mov    r8,rdx
  4c7ec6:	b9 00 00 00 00       	mov    ecx,0x0
  4c7ecb:	ba 01 00 00 00       	mov    edx,0x1
  4c7ed0:	48 89 c7             	mov    rdi,rax
  4c7ed3:	ff d3                	call   rbx
  4c7ed5:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  4c7edc:	eb 71                	jmp    4c7f4f
  4c7ede:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c7ee2:	48 89 c7             	mov    rdi,rax
  4c7ee5:	e8 5c 2c ff ff       	call   4bab46
  4c7eea:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7eed:	48 83 c2 50          	add    rdx,0x50
  4c7ef1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7ef4:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  4c7ef7:	83 c2 02             	add    edx,0x2
  4c7efa:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  4c7efd:	8d 71 02             	lea    esi,[rcx+0x2]
  4c7f00:	48 8d 4d 8c          	lea    rcx,[rbp-0x74]
  4c7f04:	49 89 c8             	mov    r8,rcx
  4c7f07:	b9 00 00 00 00       	mov    ecx,0x0
  4c7f0c:	48 89 c7             	mov    rdi,rax
  4c7f0f:	ff d3                	call   rbx
  4c7f11:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  4c7f14:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  4c7f17:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  4c7f1a:	48 8b b5 48 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xb8]
  4c7f21:	48 63 da             	movsxd rbx,edx
  4c7f24:	48 63 d0             	movsxd rdx,eax
  4c7f27:	48 89 d0             	mov    rax,rdx
  4c7f2a:	48 c1 e0 02          	shl    rax,0x2
  4c7f2e:	48 01 d0             	add    rax,rdx
  4c7f31:	48 89 c2             	mov    rdx,rax
  4c7f34:	48 c1 e2 05          	shl    rdx,0x5
  4c7f38:	48 01 d0             	add    rax,rdx
  4c7f3b:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  4c7f3f:	48 01 d8             	add    rax,rbx
  4c7f42:	48 05 10 40 06 00    	add    rax,0x64010
  4c7f48:	88 48 08             	mov    BYTE PTR [rax+0x8],cl
  4c7f4b:	83 45 c8 01          	add    DWORD PTR [rbp-0x38],0x1
  4c7f4f:	81 7d c8 a4 00 00 00 	cmp    DWORD PTR [rbp-0x38],0xa4
  4c7f56:	0f 9e c0             	setle  al
  4c7f59:	84 c0                	test   al,al
  4c7f5b:	75 81                	jne    4c7ede
  4c7f5d:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  4c7f61:	83 7d c4 62          	cmp    DWORD PTR [rbp-0x3c],0x62
  4c7f65:	0f 9e c0             	setle  al
  4c7f68:	84 c0                	test   al,al
  4c7f6a:	0f 85 33 ff ff ff    	jne    4c7ea3
  4c7f70:	ba 00 00 00 00       	mov    edx,0x0
  4c7f75:	be 00 00 00 00       	mov    esi,0x0
  4c7f7a:	48 8d 3d a7 96 e9 00 	lea    rdi,[rip+0xe996a7]        # 1361628
  4c7f81:	e8 4e 21 a9 00       	call   f5a0d4
  4c7f86:	48 89 c2             	mov    rdx,rax
  4c7f89:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c7f8d:	48 89 d6             	mov    rsi,rdx
  4c7f90:	48 89 c7             	mov    rdi,rax
  4c7f93:	e8 36 2b ff ff       	call   4baace
  4c7f98:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c7f9c:	48 89 c7             	mov    rdi,rax
  4c7f9f:	e8 8a 2b ff ff       	call   4bab2e
  4c7fa4:	84 c0                	test   al,al
  4c7fa6:	0f 84 a0 00 00 00    	je     4c804c
  4c7fac:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  4c7fb3:	e9 85 00 00 00       	jmp    4c803d
  4c7fb8:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  4c7fbf:	eb 6d                	jmp    4c802e
  4c7fc1:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c7fc5:	48 89 c7             	mov    rdi,rax
  4c7fc8:	e8 79 2b ff ff       	call   4bab46
  4c7fcd:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c7fd0:	48 83 c2 50          	add    rdx,0x50
  4c7fd4:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c7fd7:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  4c7fda:	83 c2 02             	add    edx,0x2
  4c7fdd:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  4c7fe0:	8d 71 02             	lea    esi,[rcx+0x2]
  4c7fe3:	48 8d 4d 84          	lea    rcx,[rbp-0x7c]
  4c7fe7:	49 89 c8             	mov    r8,rcx
  4c7fea:	b9 00 00 00 00       	mov    ecx,0x0
  4c7fef:	48 89 c7             	mov    rdi,rax
  4c7ff2:	ff d3                	call   rbx
  4c7ff4:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4c7ff7:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  4c7ffa:	8b 4d 84             	mov    ecx,DWORD PTR [rbp-0x7c]
  4c7ffd:	89 cb                	mov    ebx,ecx
  4c7fff:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  4c8006:	48 63 f2             	movsxd rsi,edx
  4c8009:	48 63 d0             	movsxd rdx,eax
  4c800c:	48 89 d0             	mov    rax,rdx
  4c800f:	48 c1 e0 02          	shl    rax,0x2
  4c8013:	48 01 d0             	add    rax,rdx
  4c8016:	48 01 c0             	add    rax,rax
  4c8019:	48 01 d0             	add    rax,rdx
  4c801c:	48 01 f0             	add    rax,rsi
  4c801f:	48 05 40 40 03 00    	add    rax,0x34040
  4c8025:	66 89 5c 41 0c       	mov    WORD PTR [rcx+rax*2+0xc],bx
  4c802a:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  4c802e:	83 7d d0 0a          	cmp    DWORD PTR [rbp-0x30],0xa
  4c8032:	0f 9e c0             	setle  al
  4c8035:	84 c0                	test   al,al
  4c8037:	75 88                	jne    4c7fc1
  4c8039:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  4c803d:	83 7d cc 07          	cmp    DWORD PTR [rbp-0x34],0x7
  4c8041:	0f 9e c0             	setle  al
  4c8044:	84 c0                	test   al,al
  4c8046:	0f 85 6c ff ff ff    	jne    4c7fb8
  4c804c:	ba 00 00 00 00       	mov    edx,0x0
  4c8051:	be 00 00 00 00       	mov    esi,0x0
  4c8056:	48 8d 3d f3 95 e9 00 	lea    rdi,[rip+0xe995f3]        # 1361650
  4c805d:	e8 72 20 a9 00       	call   f5a0d4
  4c8062:	48 89 c2             	mov    rdx,rax
  4c8065:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8069:	48 89 d6             	mov    rsi,rdx
  4c806c:	48 89 c7             	mov    rdi,rax
  4c806f:	e8 5a 2a ff ff       	call   4baace
  4c8074:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8078:	48 89 c7             	mov    rdi,rax
  4c807b:	e8 ae 2a ff ff       	call   4bab2e
  4c8080:	84 c0                	test   al,al
  4c8082:	0f 84 a0 00 00 00    	je     4c8128
  4c8088:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4c808f:	e9 85 00 00 00       	jmp    4c8119
  4c8094:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4c809b:	eb 6d                	jmp    4c810a
  4c809d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c80a1:	48 89 c7             	mov    rdi,rax
  4c80a4:	e8 9d 2a ff ff       	call   4bab46
  4c80a9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c80ac:	48 83 c2 50          	add    rdx,0x50
  4c80b0:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c80b3:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4c80b6:	83 c2 02             	add    edx,0x2
  4c80b9:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  4c80bc:	8d 71 02             	lea    esi,[rcx+0x2]
  4c80bf:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  4c80c3:	49 89 c8             	mov    r8,rcx
  4c80c6:	b9 00 00 00 00       	mov    ecx,0x0
  4c80cb:	48 89 c7             	mov    rdi,rax
  4c80ce:	ff d3                	call   rbx
  4c80d0:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4c80d3:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4c80d6:	8b 4d 80             	mov    ecx,DWORD PTR [rbp-0x80]
  4c80d9:	89 cb                	mov    ebx,ecx
  4c80db:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  4c80e2:	48 63 f2             	movsxd rsi,edx
  4c80e5:	48 63 d0             	movsxd rdx,eax
  4c80e8:	48 89 d0             	mov    rax,rdx
  4c80eb:	48 c1 e0 02          	shl    rax,0x2
  4c80ef:	48 01 d0             	add    rax,rdx
  4c80f2:	48 01 c0             	add    rax,rax
  4c80f5:	48 01 d0             	add    rax,rdx
  4c80f8:	48 01 f0             	add    rax,rsi
  4c80fb:	48 05 98 40 03 00    	add    rax,0x34098
  4c8101:	66 89 5c 41 0c       	mov    WORD PTR [rcx+rax*2+0xc],bx
  4c8106:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  4c810a:	83 7d d8 0a          	cmp    DWORD PTR [rbp-0x28],0xa
  4c810e:	0f 9e c0             	setle  al
  4c8111:	84 c0                	test   al,al
  4c8113:	75 88                	jne    4c809d
  4c8115:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  4c8119:	83 7d d4 07          	cmp    DWORD PTR [rbp-0x2c],0x7
  4c811d:	0f 9e c0             	setle  al
  4c8120:	84 c0                	test   al,al
  4c8122:	0f 85 6c ff ff ff    	jne    4c8094
  4c8128:	ba 00 00 00 00       	mov    edx,0x0
  4c812d:	be 00 00 00 00       	mov    esi,0x0
  4c8132:	48 8d 3d 3d 95 e9 00 	lea    rdi,[rip+0xe9953d]        # 1361676
  4c8139:	e8 96 1f a9 00       	call   f5a0d4
  4c813e:	48 89 c2             	mov    rdx,rax
  4c8141:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8145:	48 89 d6             	mov    rsi,rdx
  4c8148:	48 89 c7             	mov    rdi,rax
  4c814b:	e8 7e 29 ff ff       	call   4baace
  4c8150:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8154:	48 89 c7             	mov    rdi,rax
  4c8157:	e8 d2 29 ff ff       	call   4bab2e
  4c815c:	84 c0                	test   al,al
  4c815e:	0f 84 95 00 00 00    	je     4c81f9
  4c8164:	c7 45 dc 02 00 00 00 	mov    DWORD PTR [rbp-0x24],0x2
  4c816b:	eb 7d                	jmp    4c81ea
  4c816d:	c7 45 e0 02 00 00 00 	mov    DWORD PTR [rbp-0x20],0x2
  4c8174:	eb 65                	jmp    4c81db
  4c8176:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c817a:	48 89 c7             	mov    rdi,rax
  4c817d:	e8 c4 29 ff ff       	call   4bab46
  4c8182:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8185:	48 83 c2 50          	add    rdx,0x50
  4c8189:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c818c:	48 8d 8d 7c ff ff ff 	lea    rcx,[rbp-0x84]
  4c8193:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  4c8196:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  4c8199:	49 89 c8             	mov    r8,rcx
  4c819c:	b9 00 00 00 00       	mov    ecx,0x0
  4c81a1:	48 89 c7             	mov    rdi,rax
  4c81a4:	ff d3                	call   rbx
  4c81a6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4c81a9:	8d 50 fe             	lea    edx,[rax-0x2]
  4c81ac:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  4c81af:	8d 70 fe             	lea    esi,[rax-0x2]
  4c81b2:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  4c81b8:	89 c3                	mov    ebx,eax
  4c81ba:	48 8b 0d 47 55 9c 01 	mov    rcx,QWORD PTR [rip+0x19c5547]        # 1e8d708
  4c81c1:	48 63 f6             	movsxd rsi,esi
  4c81c4:	48 63 d2             	movsxd rdx,edx
  4c81c7:	48 89 d0             	mov    rax,rdx
  4c81ca:	48 c1 e0 03          	shl    rax,0x3
  4c81ce:	48 29 d0             	sub    rax,rdx
  4c81d1:	48 01 f0             	add    rax,rsi
  4c81d4:	88 1c 08             	mov    BYTE PTR [rax+rcx*1],bl
  4c81d7:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  4c81db:	83 7d e0 08          	cmp    DWORD PTR [rbp-0x20],0x8
  4c81df:	0f 9e c0             	setle  al
  4c81e2:	84 c0                	test   al,al
  4c81e4:	75 90                	jne    4c8176
  4c81e6:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  4c81ea:	83 7d dc 08          	cmp    DWORD PTR [rbp-0x24],0x8
  4c81ee:	0f 9e c0             	setle  al
  4c81f1:	84 c0                	test   al,al
  4c81f3:	0f 85 74 ff ff ff    	jne    4c816d
  4c81f9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8200:	48 05 30 88 06 00    	add    rax,0x68830
  4c8206:	be 00 00 00 00       	mov    esi,0x0
  4c820b:	48 89 c7             	mov    rdi,rax
  4c820e:	e8 59 10 17 00       	call   63926c
  4c8213:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c821a:	48 05 48 88 06 00    	add    rax,0x68848
  4c8220:	48 89 c7             	mov    rdi,rax
  4c8223:	e8 54 ba 2d 00       	call   7a3c7c
  4c8228:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c822f:	48 05 74 6f 12 00    	add    rax,0x126f74
  4c8235:	ba 50 00 00 00       	mov    edx,0x50
  4c823a:	be 00 00 00 00       	mov    esi,0x0
  4c823f:	48 89 c7             	mov    rdi,rax
  4c8242:	e8 21 30 f8 ff       	call   44b268
  4c8247:	ba 00 00 00 00       	mov    edx,0x0
  4c824c:	be 00 00 00 00       	mov    esi,0x0
  4c8251:	48 8d 3d 40 94 e9 00 	lea    rdi,[rip+0xe99440]        # 1361698
  4c8258:	e8 cb e8 a8 00       	call   f56b28
  4c825d:	48 89 c2             	mov    rdx,rax
  4c8260:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c8264:	48 89 d6             	mov    rsi,rdx
  4c8267:	48 89 c7             	mov    rdi,rax
  4c826a:	e8 93 36 f9 ff       	call   45b902
  4c826f:	48 85 c0             	test   rax,rax
  4c8272:	0f 95 c0             	setne  al
  4c8275:	84 c0                	test   al,al
  4c8277:	0f 84 71 01 00 00    	je     4c83ee
  4c827d:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4c8284:	e9 56 01 00 00       	jmp    4c83df
  4c8289:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4c828c:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  4c8293:	48 8d 35 1d 94 e9 00 	lea    rsi,[rip+0xe9941d]        # 13616b7
  4c829a:	48 89 c7             	mov    rdi,rax
  4c829d:	b8 00 00 00 00       	mov    eax,0x0
  4c82a2:	e8 11 3d f8 ff       	call   44bfb8
  4c82a7:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c82ab:	48 89 c7             	mov    rdi,rax
  4c82ae:	e8 97 36 f9 ff       	call   45b94a
  4c82b3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c82b6:	48 83 c2 50          	add    rdx,0x50
  4c82ba:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c82bd:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4c82c0:	48 63 d2             	movsxd rdx,edx
  4c82c3:	48 81 c2 f7 26 01 00 	add    rdx,0x126f7
  4c82ca:	48 c1 e2 04          	shl    rdx,0x4
  4c82ce:	48 03 95 48 ff ff ff 	add    rdx,QWORD PTR [rbp-0xb8]
  4c82d5:	48 83 c2 04          	add    rdx,0x4
  4c82d9:	48 8d b5 50 ff ff ff 	lea    rsi,[rbp-0xb0]
  4c82e0:	49 89 d0             	mov    r8,rdx
  4c82e3:	b9 00 00 00 00       	mov    ecx,0x0
  4c82e8:	48 8d 15 cb 93 e9 00 	lea    rdx,[rip+0xe993cb]        # 13616ba
  4c82ef:	48 89 c7             	mov    rdi,rax
  4c82f2:	ff d3                	call   rbx
  4c82f4:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c82f8:	48 89 c7             	mov    rdi,rax
  4c82fb:	e8 4a 36 f9 ff       	call   45b94a
  4c8300:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8303:	48 83 c2 50          	add    rdx,0x50
  4c8307:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c830a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4c830d:	48 63 d2             	movsxd rdx,edx
  4c8310:	48 81 c2 f7 26 01 00 	add    rdx,0x126f7
  4c8317:	48 c1 e2 04          	shl    rdx,0x4
  4c831b:	48 03 95 48 ff ff ff 	add    rdx,QWORD PTR [rbp-0xb8]
  4c8322:	48 83 c2 08          	add    rdx,0x8
  4c8326:	48 8d b5 50 ff ff ff 	lea    rsi,[rbp-0xb0]
  4c832d:	49 89 d0             	mov    r8,rdx
  4c8330:	b9 00 00 00 00       	mov    ecx,0x0
  4c8335:	48 8d 15 84 93 e9 00 	lea    rdx,[rip+0xe99384]        # 13616c0
  4c833c:	48 89 c7             	mov    rdi,rax
  4c833f:	ff d3                	call   rbx
  4c8341:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c8345:	48 89 c7             	mov    rdi,rax
  4c8348:	e8 fd 35 f9 ff       	call   45b94a
  4c834d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8350:	48 83 c2 50          	add    rdx,0x50
  4c8354:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8357:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4c835a:	48 63 d2             	movsxd rdx,edx
  4c835d:	48 81 c2 f7 26 01 00 	add    rdx,0x126f7
  4c8364:	48 c1 e2 04          	shl    rdx,0x4
  4c8368:	48 03 95 48 ff ff ff 	add    rdx,QWORD PTR [rbp-0xb8]
  4c836f:	48 83 c2 0c          	add    rdx,0xc
  4c8373:	48 8d b5 50 ff ff ff 	lea    rsi,[rbp-0xb0]
  4c837a:	49 89 d0             	mov    r8,rdx
  4c837d:	b9 00 00 00 00       	mov    ecx,0x0
  4c8382:	48 8d 15 3d 93 e9 00 	lea    rdx,[rip+0xe9933d]        # 13616c6
  4c8389:	48 89 c7             	mov    rdi,rax
  4c838c:	ff d3                	call   rbx
  4c838e:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c8392:	48 89 c7             	mov    rdi,rax
  4c8395:	e8 b0 35 f9 ff       	call   45b94a
  4c839a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c839d:	48 83 c2 50          	add    rdx,0x50
  4c83a1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c83a4:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4c83a7:	48 63 d2             	movsxd rdx,edx
  4c83aa:	48 81 c2 f7 26 01 00 	add    rdx,0x126f7
  4c83b1:	48 c1 e2 04          	shl    rdx,0x4
  4c83b5:	48 03 95 48 ff ff ff 	add    rdx,QWORD PTR [rbp-0xb8]
  4c83bc:	48 83 c2 10          	add    rdx,0x10
  4c83c0:	48 8d b5 50 ff ff ff 	lea    rsi,[rbp-0xb0]
  4c83c7:	49 89 d0             	mov    r8,rdx
  4c83ca:	b9 00 00 00 00       	mov    ecx,0x0
  4c83cf:	48 8d 15 fc 92 e9 00 	lea    rdx,[rip+0xe992fc]        # 13616d2
  4c83d6:	48 89 c7             	mov    rdi,rax
  4c83d9:	ff d3                	call   rbx
  4c83db:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  4c83df:	83 7d e4 04          	cmp    DWORD PTR [rbp-0x1c],0x4
  4c83e3:	0f 9e c0             	setle  al
  4c83e6:	84 c0                	test   al,al
  4c83e8:	0f 85 9b fe ff ff    	jne    4c8289
  4c83ee:	ba 00 00 00 00       	mov    edx,0x0
  4c83f3:	be 00 00 00 00       	mov    esi,0x0
  4c83f8:	48 8d 3d e9 92 e9 00 	lea    rdi,[rip+0xe992e9]        # 13616e8
  4c83ff:	e8 24 e7 a8 00       	call   f56b28
  4c8404:	48 89 c2             	mov    rdx,rax
  4c8407:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c840b:	48 89 d6             	mov    rsi,rdx
  4c840e:	48 89 c7             	mov    rdi,rax
  4c8411:	e8 ec 34 f9 ff       	call   45b902
  4c8416:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c841a:	48 89 c7             	mov    rdi,rax
  4c841d:	e8 10 35 f9 ff       	call   45b932
  4c8422:	84 c0                	test   al,al
  4c8424:	0f 84 b9 01 00 00    	je     4c85e3
  4c842a:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c842e:	48 89 c7             	mov    rdi,rax
  4c8431:	e8 14 35 f9 ff       	call   45b94a
  4c8436:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8439:	48 83 c2 50          	add    rdx,0x50
  4c843d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8440:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8447:	48 81 c2 58 6f 12 00 	add    rdx,0x126f58
  4c844e:	49 89 d0             	mov    r8,rdx
  4c8451:	b9 00 00 00 00       	mov    ecx,0x0
  4c8456:	48 8d 15 aa 92 e9 00 	lea    rdx,[rip+0xe992aa]        # 1361707
  4c845d:	48 8d 35 bb 92 e9 00 	lea    rsi,[rip+0xe992bb]        # 136171f
  4c8464:	48 89 c7             	mov    rdi,rax
  4c8467:	ff d3                	call   rbx
  4c8469:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c846d:	48 89 c7             	mov    rdi,rax
  4c8470:	e8 d5 34 f9 ff       	call   45b94a
  4c8475:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8478:	48 83 c2 50          	add    rdx,0x50
  4c847c:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c847f:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8486:	48 81 c2 5c 6f 12 00 	add    rdx,0x126f5c
  4c848d:	49 89 d0             	mov    r8,rdx
  4c8490:	b9 00 00 00 00       	mov    ecx,0x0
  4c8495:	48 8d 15 8b 92 e9 00 	lea    rdx,[rip+0xe9928b]        # 1361727
  4c849c:	48 8d 35 7c 92 e9 00 	lea    rsi,[rip+0xe9927c]        # 136171f
  4c84a3:	48 89 c7             	mov    rdi,rax
  4c84a6:	ff d3                	call   rbx
  4c84a8:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c84ac:	48 89 c7             	mov    rdi,rax
  4c84af:	e8 96 34 f9 ff       	call   45b94a
  4c84b4:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c84b7:	48 83 c2 50          	add    rdx,0x50
  4c84bb:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c84be:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c84c5:	48 81 c2 60 6f 12 00 	add    rdx,0x126f60
  4c84cc:	49 89 d0             	mov    r8,rdx
  4c84cf:	b9 00 00 00 00       	mov    ecx,0x0
  4c84d4:	48 8d 15 61 92 e9 00 	lea    rdx,[rip+0xe99261]        # 136173c
  4c84db:	48 8d 35 64 92 e9 00 	lea    rsi,[rip+0xe99264]        # 1361746
  4c84e2:	48 89 c7             	mov    rdi,rax
  4c84e5:	ff d3                	call   rbx
  4c84e7:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c84eb:	48 89 c7             	mov    rdi,rax
  4c84ee:	e8 57 34 f9 ff       	call   45b94a
  4c84f3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c84f6:	48 83 c2 50          	add    rdx,0x50
  4c84fa:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c84fd:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8504:	48 81 c2 64 6f 12 00 	add    rdx,0x126f64
  4c850b:	49 89 d0             	mov    r8,rdx
  4c850e:	b9 00 00 00 00       	mov    ecx,0x0
  4c8513:	48 8d 15 35 92 e9 00 	lea    rdx,[rip+0xe99235]        # 136174f
  4c851a:	48 8d 35 3d 92 e9 00 	lea    rsi,[rip+0xe9923d]        # 136175e
  4c8521:	48 89 c7             	mov    rdi,rax
  4c8524:	ff d3                	call   rbx
  4c8526:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c852a:	48 89 c7             	mov    rdi,rax
  4c852d:	e8 18 34 f9 ff       	call   45b94a
  4c8532:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8535:	48 83 c2 50          	add    rdx,0x50
  4c8539:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c853c:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8543:	48 81 c2 68 6f 12 00 	add    rdx,0x126f68
  4c854a:	49 89 d0             	mov    r8,rdx
  4c854d:	b9 00 00 00 00       	mov    ecx,0x0
  4c8552:	48 8d 15 0a 92 e9 00 	lea    rdx,[rip+0xe9920a]        # 1361763
  4c8559:	48 8d 35 e6 91 e9 00 	lea    rsi,[rip+0xe991e6]        # 1361746
  4c8560:	48 89 c7             	mov    rdi,rax
  4c8563:	ff d3                	call   rbx
  4c8565:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c8569:	48 89 c7             	mov    rdi,rax
  4c856c:	e8 d9 33 f9 ff       	call   45b94a
  4c8571:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8574:	48 83 c2 50          	add    rdx,0x50
  4c8578:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c857b:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8582:	48 81 c2 6c 6f 12 00 	add    rdx,0x126f6c
  4c8589:	49 89 d0             	mov    r8,rdx
  4c858c:	b9 00 00 00 00       	mov    ecx,0x0
  4c8591:	48 8d 15 db 91 e9 00 	lea    rdx,[rip+0xe991db]        # 1361773
  4c8598:	48 8d 35 a7 91 e9 00 	lea    rsi,[rip+0xe991a7]        # 1361746
  4c859f:	48 89 c7             	mov    rdi,rax
  4c85a2:	ff d3                	call   rbx
  4c85a4:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c85a8:	48 89 c7             	mov    rdi,rax
  4c85ab:	e8 9a 33 f9 ff       	call   45b94a
  4c85b0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c85b3:	48 83 c2 50          	add    rdx,0x50
  4c85b7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c85ba:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c85c1:	48 81 c2 70 6f 12 00 	add    rdx,0x126f70
  4c85c8:	49 89 d0             	mov    r8,rdx
  4c85cb:	b9 00 00 00 00       	mov    ecx,0x0
  4c85d0:	48 8d 15 a7 91 e9 00 	lea    rdx,[rip+0xe991a7]        # 136177e
  4c85d7:	48 8d 35 68 91 e9 00 	lea    rsi,[rip+0xe99168]        # 1361746
  4c85de:	48 89 c7             	mov    rdi,rax
  4c85e1:	ff d3                	call   rbx
  4c85e3:	ba 00 00 00 00       	mov    edx,0x0
  4c85e8:	be 00 00 00 00       	mov    esi,0x0
  4c85ed:	48 8d 3d 9c 91 e9 00 	lea    rdi,[rip+0xe9919c]        # 1361790
  4c85f4:	e8 db 1a a9 00       	call   f5a0d4
  4c85f9:	48 89 c2             	mov    rdx,rax
  4c85fc:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8600:	48 89 d6             	mov    rsi,rdx
  4c8603:	48 89 c7             	mov    rdi,rax
  4c8606:	e8 c3 24 ff ff       	call   4baace
  4c860b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8612:	48 05 ec 81 06 00    	add    rax,0x681ec
  4c8618:	ba 20 03 00 00       	mov    edx,0x320
  4c861d:	be 00 00 00 00       	mov    esi,0x0
  4c8622:	48 89 c7             	mov    rdi,rax
  4c8625:	e8 3e 2c f8 ff       	call   44b268
  4c862a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8631:	48 05 0c 85 06 00    	add    rax,0x6850c
  4c8637:	ba 20 03 00 00       	mov    edx,0x320
  4c863c:	be 00 00 00 00       	mov    esi,0x0
  4c8641:	48 89 c7             	mov    rdi,rax
  4c8644:	e8 1f 2c f8 ff       	call   44b268
  4c8649:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c864d:	48 89 c7             	mov    rdi,rax
  4c8650:	e8 d9 24 ff ff       	call   4bab2e
  4c8655:	84 c0                	test   al,al
  4c8657:	0f 84 1c 03 00 00    	je     4c8979
  4c865d:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  4c8664:	e9 01 03 00 00       	jmp    4c896a
  4c8669:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c866d:	48 89 c7             	mov    rdi,rax
  4c8670:	e8 d1 24 ff ff       	call   4bab46
  4c8675:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8678:	48 83 c2 50          	add    rdx,0x50
  4c867c:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c867f:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c8682:	8d 72 01             	lea    esi,[rdx+0x1]
  4c8685:	48 8d 95 74 ff ff ff 	lea    rdx,[rbp-0x8c]
  4c868c:	49 89 d0             	mov    r8,rdx
  4c868f:	b9 00 00 00 00       	mov    ecx,0x0
  4c8694:	ba 01 00 00 00       	mov    edx,0x1
  4c8699:	48 89 c7             	mov    rdi,rax
  4c869c:	ff d3                	call   rbx
  4c869e:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c86a2:	48 89 c7             	mov    rdi,rax
  4c86a5:	e8 9c 24 ff ff       	call   4bab46
  4c86aa:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c86ad:	48 83 c2 50          	add    rdx,0x50
  4c86b1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c86b4:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c86b7:	8d 72 01             	lea    esi,[rdx+0x1]
  4c86ba:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c86c1:	49 89 d0             	mov    r8,rdx
  4c86c4:	b9 00 00 00 00       	mov    ecx,0x0
  4c86c9:	ba 02 00 00 00       	mov    edx,0x2
  4c86ce:	48 89 c7             	mov    rdi,rax
  4c86d1:	ff d3                	call   rbx
  4c86d3:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c86d9:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c86df:	89 c2                	mov    edx,eax
  4c86e1:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c86e8:	48 63 c9             	movsxd rcx,ecx
  4c86eb:	48 81 c1 f0 40 03 00 	add    rcx,0x340f0
  4c86f2:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c86f7:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c86fb:	48 89 c7             	mov    rdi,rax
  4c86fe:	e8 43 24 ff ff       	call   4bab46
  4c8703:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8706:	48 83 c2 50          	add    rdx,0x50
  4c870a:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c870d:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c8710:	8d 72 01             	lea    esi,[rdx+0x1]
  4c8713:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c871a:	49 89 d0             	mov    r8,rdx
  4c871d:	b9 00 00 00 00       	mov    ecx,0x0
  4c8722:	ba 03 00 00 00       	mov    edx,0x3
  4c8727:	48 89 c7             	mov    rdi,rax
  4c872a:	ff d3                	call   rbx
  4c872c:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c8732:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c8738:	89 c2                	mov    edx,eax
  4c873a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8741:	48 63 c9             	movsxd rcx,ecx
  4c8744:	48 81 c1 80 42 03 00 	add    rcx,0x34280
  4c874b:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c8750:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8754:	48 89 c7             	mov    rdi,rax
  4c8757:	e8 ea 23 ff ff       	call   4bab46
  4c875c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c875f:	48 83 c2 50          	add    rdx,0x50
  4c8763:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8766:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c8769:	8d 72 01             	lea    esi,[rdx+0x1]
  4c876c:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c8773:	49 89 d0             	mov    r8,rdx
  4c8776:	b9 00 00 00 00       	mov    ecx,0x0
  4c877b:	ba 04 00 00 00       	mov    edx,0x4
  4c8780:	48 89 c7             	mov    rdi,rax
  4c8783:	ff d3                	call   rbx
  4c8785:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c878b:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c8791:	89 c2                	mov    edx,eax
  4c8793:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c879a:	48 63 c9             	movsxd rcx,ecx
  4c879d:	48 81 c1 54 41 03 00 	add    rcx,0x34154
  4c87a4:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c87a9:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c87ad:	48 89 c7             	mov    rdi,rax
  4c87b0:	e8 91 23 ff ff       	call   4bab46
  4c87b5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c87b8:	48 83 c2 50          	add    rdx,0x50
  4c87bc:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c87bf:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c87c2:	8d 72 01             	lea    esi,[rdx+0x1]
  4c87c5:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c87cc:	49 89 d0             	mov    r8,rdx
  4c87cf:	b9 00 00 00 00       	mov    ecx,0x0
  4c87d4:	ba 05 00 00 00       	mov    edx,0x5
  4c87d9:	48 89 c7             	mov    rdi,rax
  4c87dc:	ff d3                	call   rbx
  4c87de:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c87e4:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c87ea:	89 c2                	mov    edx,eax
  4c87ec:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c87f3:	48 63 c9             	movsxd rcx,ecx
  4c87f6:	48 81 c1 e4 42 03 00 	add    rcx,0x342e4
  4c87fd:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c8802:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8806:	48 89 c7             	mov    rdi,rax
  4c8809:	e8 38 23 ff ff       	call   4bab46
  4c880e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8811:	48 83 c2 50          	add    rdx,0x50
  4c8815:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8818:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c881b:	8d 72 01             	lea    esi,[rdx+0x1]
  4c881e:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c8825:	49 89 d0             	mov    r8,rdx
  4c8828:	b9 00 00 00 00       	mov    ecx,0x0
  4c882d:	ba 06 00 00 00       	mov    edx,0x6
  4c8832:	48 89 c7             	mov    rdi,rax
  4c8835:	ff d3                	call   rbx
  4c8837:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c883d:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c8843:	89 c2                	mov    edx,eax
  4c8845:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c884c:	48 63 c9             	movsxd rcx,ecx
  4c884f:	48 81 c1 b8 41 03 00 	add    rcx,0x341b8
  4c8856:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c885b:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c885f:	48 89 c7             	mov    rdi,rax
  4c8862:	e8 df 22 ff ff       	call   4bab46
  4c8867:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c886a:	48 83 c2 50          	add    rdx,0x50
  4c886e:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8871:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c8874:	8d 72 01             	lea    esi,[rdx+0x1]
  4c8877:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c887e:	49 89 d0             	mov    r8,rdx
  4c8881:	b9 00 00 00 00       	mov    ecx,0x0
  4c8886:	ba 07 00 00 00       	mov    edx,0x7
  4c888b:	48 89 c7             	mov    rdi,rax
  4c888e:	ff d3                	call   rbx
  4c8890:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c8896:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c889c:	89 c2                	mov    edx,eax
  4c889e:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c88a5:	48 63 c9             	movsxd rcx,ecx
  4c88a8:	48 81 c1 48 43 03 00 	add    rcx,0x34348
  4c88af:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c88b4:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c88b8:	48 89 c7             	mov    rdi,rax
  4c88bb:	e8 86 22 ff ff       	call   4bab46
  4c88c0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c88c3:	48 83 c2 50          	add    rdx,0x50
  4c88c7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c88ca:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c88cd:	8d 72 01             	lea    esi,[rdx+0x1]
  4c88d0:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c88d7:	49 89 d0             	mov    r8,rdx
  4c88da:	b9 00 00 00 00       	mov    ecx,0x0
  4c88df:	ba 08 00 00 00       	mov    edx,0x8
  4c88e4:	48 89 c7             	mov    rdi,rax
  4c88e7:	ff d3                	call   rbx
  4c88e9:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c88ef:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c88f5:	89 c2                	mov    edx,eax
  4c88f7:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c88fe:	48 63 c9             	movsxd rcx,ecx
  4c8901:	48 81 c1 1c 42 03 00 	add    rcx,0x3421c
  4c8908:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c890d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8911:	48 89 c7             	mov    rdi,rax
  4c8914:	e8 2d 22 ff ff       	call   4bab46
  4c8919:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c891c:	48 83 c2 50          	add    rdx,0x50
  4c8920:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8923:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4c8926:	8d 72 01             	lea    esi,[rdx+0x1]
  4c8929:	48 8d 95 78 ff ff ff 	lea    rdx,[rbp-0x88]
  4c8930:	49 89 d0             	mov    r8,rdx
  4c8933:	b9 00 00 00 00       	mov    ecx,0x0
  4c8938:	ba 09 00 00 00       	mov    edx,0x9
  4c893d:	48 89 c7             	mov    rdi,rax
  4c8940:	ff d3                	call   rbx
  4c8942:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  4c8948:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  4c894e:	89 c2                	mov    edx,eax
  4c8950:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8957:	48 63 c9             	movsxd rcx,ecx
  4c895a:	48 81 c1 ac 43 03 00 	add    rcx,0x343ac
  4c8961:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  4c8966:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4c896a:	83 7d e8 63          	cmp    DWORD PTR [rbp-0x18],0x63
  4c896e:	0f 9e c0             	setle  al
  4c8971:	84 c0                	test   al,al
  4c8973:	0f 85 f0 fc ff ff    	jne    4c8669
  4c8979:	ba 00 00 00 00       	mov    edx,0x0
  4c897e:	be 01 00 00 00       	mov    esi,0x1
  4c8983:	48 8d 3d 2a 8e e9 00 	lea    rdi,[rip+0xe98e2a]        # 13617b4
  4c898a:	e8 99 e1 a8 00       	call   f56b28
  4c898f:	48 89 c2             	mov    rdx,rax
  4c8992:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c8996:	48 89 d6             	mov    rsi,rdx
  4c8999:	48 89 c7             	mov    rdi,rax
  4c899c:	e8 61 2f f9 ff       	call   45b902
  4c89a1:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c89a5:	48 89 c7             	mov    rdi,rax
  4c89a8:	e8 85 2f f9 ff       	call   45b932
  4c89ad:	b9 00 00 10 00       	mov    ecx,0x100000
  4c89b2:	48 8d 15 0d 8e e9 00 	lea    rdx,[rip+0xe98e0d]        # 13617c6
  4c89b9:	48 8d 35 10 8e e9 00 	lea    rsi,[rip+0xe98e10]        # 13617d0
  4c89c0:	48 8b 05 a9 36 9c 01 	mov    rax,QWORD PTR [rip+0x19c36a9]        # 1e8c070
  4c89c7:	48 89 c7             	mov    rdi,rax
  4c89ca:	e8 39 68 a9 00       	call   f5f208
  4c89cf:	b9 00 00 10 00       	mov    ecx,0x100000
  4c89d4:	48 8d 15 05 8e e9 00 	lea    rdx,[rip+0xe98e05]        # 13617e0
  4c89db:	48 8d 35 08 8e e9 00 	lea    rsi,[rip+0xe98e08]        # 13617ea
  4c89e2:	48 8b 05 0f 52 9c 01 	mov    rax,QWORD PTR [rip+0x19c520f]        # 1e8dbf8
  4c89e9:	48 89 c7             	mov    rdi,rax
  4c89ec:	e8 17 68 a9 00       	call   f5f208
  4c89f1:	b9 00 00 10 00       	mov    ecx,0x100000
  4c89f6:	48 8d 15 f9 8d e9 00 	lea    rdx,[rip+0xe98df9]        # 13617f6
  4c89fd:	48 8d 35 fa 8d e9 00 	lea    rsi,[rip+0xe98dfa]        # 13617fe
  4c8a04:	48 8b 05 0d 44 9c 01 	mov    rax,QWORD PTR [rip+0x19c440d]        # 1e8ce18
  4c8a0b:	48 89 c7             	mov    rdi,rax
  4c8a0e:	e8 f5 67 a9 00       	call   f5f208
  4c8a13:	b9 00 00 10 00       	mov    ecx,0x100000
  4c8a18:	48 8d 15 d7 8d e9 00 	lea    rdx,[rip+0xe98dd7]        # 13617f6
  4c8a1f:	48 8d 35 eb 8d e9 00 	lea    rsi,[rip+0xe98deb]        # 1361811
  4c8a26:	48 8b 05 13 0e 9c 01 	mov    rax,QWORD PTR [rip+0x19c0e13]        # 1e89840
  4c8a2d:	48 89 c7             	mov    rdi,rax
  4c8a30:	e8 d3 67 a9 00       	call   f5f208
  4c8a35:	b9 00 00 10 00       	mov    ecx,0x100000
  4c8a3a:	48 8d 15 e5 8d e9 00 	lea    rdx,[rip+0xe98de5]        # 1361826
  4c8a41:	48 8d 35 e6 8d e9 00 	lea    rsi,[rip+0xe98de6]        # 136182e
  4c8a48:	48 8b 05 b9 50 9c 01 	mov    rax,QWORD PTR [rip+0x19c50b9]        # 1e8db08
  4c8a4f:	48 89 c7             	mov    rdi,rax
  4c8a52:	e8 b1 67 a9 00       	call   f5f208
  4c8a57:	b9 00 00 10 00       	mov    ecx,0x100000
  4c8a5c:	48 8d 15 d8 8d e9 00 	lea    rdx,[rip+0xe98dd8]        # 136183b
  4c8a63:	48 8d 35 e0 8d e9 00 	lea    rsi,[rip+0xe98de0]        # 136184a
  4c8a6a:	48 8b 05 37 0f 9c 01 	mov    rax,QWORD PTR [rip+0x19c0f37]        # 1e899a8
  4c8a71:	48 89 c7             	mov    rdi,rax
  4c8a74:	e8 8f 67 a9 00       	call   f5f208
  4c8a79:	48 8d 15 e0 8d e9 00 	lea    rdx,[rip+0xe98de0]        # 1361860
  4c8a80:	be 00 00 00 00       	mov    esi,0x0
  4c8a85:	48 8b 05 6c 51 9c 01 	mov    rax,QWORD PTR [rip+0x19c516c]        # 1e8dbf8
  4c8a8c:	48 89 c7             	mov    rdi,rax
  4c8a8f:	b8 00 00 00 00       	mov    eax,0x0
  4c8a94:	e8 bd 6c a9 00       	call   f5f756
  4c8a99:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8aa0:	48 05 e8 39 06 00    	add    rax,0x639e8
  4c8aa6:	ba 8c 01 00 00       	mov    edx,0x18c
  4c8aab:	be 01 00 00 00       	mov    esi,0x1
  4c8ab0:	48 89 c7             	mov    rdi,rax
  4c8ab3:	e8 b0 27 f8 ff       	call   44b268
  4c8ab8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8abf:	48 05 74 3b 06 00    	add    rax,0x63b74
  4c8ac5:	ba 8c 01 00 00       	mov    edx,0x18c
  4c8aca:	be 00 00 00 00       	mov    esi,0x0
  4c8acf:	48 89 c7             	mov    rdi,rax
  4c8ad2:	e8 91 27 f8 ff       	call   44b268
  4c8ad7:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8ade:	48 05 00 3d 06 00    	add    rax,0x63d00
  4c8ae4:	ba 8c 01 00 00       	mov    edx,0x18c
  4c8ae9:	be 00 00 00 00       	mov    esi,0x0
  4c8aee:	48 89 c7             	mov    rdi,rax
  4c8af1:	e8 72 27 f8 ff       	call   44b268
  4c8af6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8afd:	48 05 8c 3e 06 00    	add    rax,0x63e8c
  4c8b03:	ba 8c 01 00 00       	mov    edx,0x18c
  4c8b08:	be 00 00 00 00       	mov    esi,0x0
  4c8b0d:	48 89 c7             	mov    rdi,rax
  4c8b10:	e8 53 27 f8 ff       	call   44b268
  4c8b15:	ba 00 00 00 00       	mov    edx,0x0
  4c8b1a:	be 00 00 00 00       	mov    esi,0x0
  4c8b1f:	48 8d 3d 02 8e e9 00 	lea    rdi,[rip+0xe98e02]        # 1361928
  4c8b26:	e8 a9 15 a9 00       	call   f5a0d4
  4c8b2b:	48 89 c2             	mov    rdx,rax
  4c8b2e:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8b32:	48 89 d6             	mov    rsi,rdx
  4c8b35:	48 89 c7             	mov    rdi,rax
  4c8b38:	e8 91 1f ff ff       	call   4baace
  4c8b3d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8b41:	48 89 c7             	mov    rdi,rax
  4c8b44:	e8 e5 1f ff ff       	call   4bab2e
  4c8b49:	84 c0                	test   al,al
  4c8b4b:	0f 84 43 01 00 00    	je     4c8c94
  4c8b51:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4c8b58:	e9 28 01 00 00       	jmp    4c8c85
  4c8b5d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8b61:	48 89 c7             	mov    rdi,rax
  4c8b64:	e8 dd 1f ff ff       	call   4bab46
  4c8b69:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8b6c:	48 83 c2 50          	add    rdx,0x50
  4c8b70:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8b73:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8b7a:	48 8d 8a e8 39 06 00 	lea    rcx,[rdx+0x639e8]
  4c8b81:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8b84:	48 63 d2             	movsxd rdx,edx
  4c8b87:	48 c1 e2 02          	shl    rdx,0x2
  4c8b8b:	48 01 d1             	add    rcx,rdx
  4c8b8e:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8b91:	8d 72 02             	lea    esi,[rdx+0x2]
  4c8b94:	49 89 c8             	mov    r8,rcx
  4c8b97:	b9 80 96 98 00       	mov    ecx,0x989680
  4c8b9c:	ba 02 00 00 00       	mov    edx,0x2
  4c8ba1:	48 89 c7             	mov    rdi,rax
  4c8ba4:	ff d3                	call   rbx
  4c8ba6:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8baa:	48 89 c7             	mov    rdi,rax
  4c8bad:	e8 94 1f ff ff       	call   4bab46
  4c8bb2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8bb5:	48 83 c2 50          	add    rdx,0x50
  4c8bb9:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8bbc:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8bc3:	48 8d 8a 74 3b 06 00 	lea    rcx,[rdx+0x63b74]
  4c8bca:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8bcd:	48 63 d2             	movsxd rdx,edx
  4c8bd0:	48 c1 e2 02          	shl    rdx,0x2
  4c8bd4:	48 01 d1             	add    rcx,rdx
  4c8bd7:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8bda:	8d 72 02             	lea    esi,[rdx+0x2]
  4c8bdd:	49 89 c8             	mov    r8,rcx
  4c8be0:	b9 80 f0 fa 02       	mov    ecx,0x2faf080
  4c8be5:	ba 03 00 00 00       	mov    edx,0x3
  4c8bea:	48 89 c7             	mov    rdi,rax
  4c8bed:	ff d3                	call   rbx
  4c8bef:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8bf3:	48 89 c7             	mov    rdi,rax
  4c8bf6:	e8 4b 1f ff ff       	call   4bab46
  4c8bfb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8bfe:	48 83 c2 50          	add    rdx,0x50
  4c8c02:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8c05:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8c0c:	48 8d 8a 00 3d 06 00 	lea    rcx,[rdx+0x63d00]
  4c8c13:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8c16:	48 63 d2             	movsxd rdx,edx
  4c8c19:	48 c1 e2 02          	shl    rdx,0x2
  4c8c1d:	48 01 d1             	add    rcx,rdx
  4c8c20:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8c23:	8d 72 02             	lea    esi,[rdx+0x2]
  4c8c26:	49 89 c8             	mov    r8,rcx
  4c8c29:	b9 10 27 00 00       	mov    ecx,0x2710
  4c8c2e:	ba 04 00 00 00       	mov    edx,0x4
  4c8c33:	48 89 c7             	mov    rdi,rax
  4c8c36:	ff d3                	call   rbx
  4c8c38:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8c3c:	48 89 c7             	mov    rdi,rax
  4c8c3f:	e8 02 1f ff ff       	call   4bab46
  4c8c44:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4c8c47:	48 83 c2 50          	add    rdx,0x50
  4c8c4b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  4c8c4e:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  4c8c55:	48 8d 8a 8c 3e 06 00 	lea    rcx,[rdx+0x63e8c]
  4c8c5c:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8c5f:	48 63 d2             	movsxd rdx,edx
  4c8c62:	48 c1 e2 02          	shl    rdx,0x2
  4c8c66:	48 01 d1             	add    rcx,rdx
  4c8c69:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4c8c6c:	8d 72 02             	lea    esi,[rdx+0x2]
  4c8c6f:	49 89 c8             	mov    r8,rcx
  4c8c72:	b9 10 27 00 00       	mov    ecx,0x2710
  4c8c77:	ba 05 00 00 00       	mov    edx,0x5
  4c8c7c:	48 89 c7             	mov    rdi,rax
  4c8c7f:	ff d3                	call   rbx
  4c8c81:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  4c8c85:	83 7d ec 62          	cmp    DWORD PTR [rbp-0x14],0x62
  4c8c89:	0f 9e c0             	setle  al
  4c8c8c:	84 c0                	test   al,al
  4c8c8e:	0f 85 c9 fe ff ff    	jne    4c8b5d
  4c8c94:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c8c9b:	48 05 80 a8 12 00    	add    rax,0x12a880
  4c8ca1:	48 89 c7             	mov    rdi,rax
  4c8ca4:	e8 79 c2 00 00       	call   4d4f22
  4c8ca9:	eb 19                	jmp    4c8cc4
  4c8cab:	89 d3                	mov    ebx,edx
  4c8cad:	49 89 c4             	mov    r12,rax
  4c8cb0:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c8cb4:	48 89 c7             	mov    rdi,rax
  4c8cb7:	e8 2c 2c f9 ff       	call   45b8e8
  4c8cbc:	4c 89 e0             	mov    rax,r12
  4c8cbf:	48 63 d3             	movsxd rdx,ebx
  4c8cc2:	eb 0e                	jmp    4c8cd2
  4c8cc4:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  4c8cc8:	48 89 c7             	mov    rdi,rax
  4c8ccb:	e8 18 2c f9 ff       	call   45b8e8
  4c8cd0:	eb 1f                	jmp    4c8cf1
  4c8cd2:	89 d3                	mov    ebx,edx
  4c8cd4:	49 89 c4             	mov    r12,rax
  4c8cd7:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8cdb:	48 89 c7             	mov    rdi,rax
  4c8cde:	e8 31 1e ff ff       	call   4bab14
  4c8ce3:	4c 89 e0             	mov    rax,r12
  4c8ce6:	48 63 d3             	movsxd rdx,ebx
  4c8ce9:	48 89 c7             	mov    rdi,rax
  4c8cec:	e8 37 2b f8 ff       	call   44b828
  4c8cf1:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  4c8cf5:	48 89 c7             	mov    rdi,rax
  4c8cf8:	e8 17 1e ff ff       	call   4bab14
  4c8cfd:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
  4c8d04:	5b                   	pop    rbx
  4c8d05:	41 5c                	pop    r12
  4c8d07:	c9                   	leave
  4c8d08:	c3                   	ret
