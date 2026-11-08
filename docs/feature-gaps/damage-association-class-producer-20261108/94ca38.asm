  94ca38:	55                   	push   rbp
  94ca39:	48 89 e5             	mov    rbp,rsp
  94ca3c:	41 54                	push   r12
  94ca3e:	53                   	push   rbx
  94ca3f:	48 81 ec 00 02 00 00 	sub    rsp,0x200
  94ca46:	48 89 bd 08 fe ff ff 	mov    QWORD PTR [rbp-0x1f8],rdi
  94ca4d:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94ca54:	48 89 c7             	mov    rdi,rax
  94ca57:	e8 24 92 00 00       	call   955c80
  94ca5c:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94ca63:	48 83 c0 30          	add    rax,0x30
  94ca67:	48 89 c7             	mov    rdi,rax
  94ca6a:	e8 b3 84 b8 ff       	call   4d4f22
  94ca6f:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94ca76:	48 c7 40 60 00 00 00 	mov    QWORD PTR [rax+0x60],0x0
  94ca7d:	00
  94ca7e:	ba 00 00 00 00       	mov    edx,0x0
  94ca83:	be 00 00 00 00       	mov    esi,0x0
  94ca88:	48 8d 3d 11 fb af 00 	lea    rdi,[rip+0xaffb11]        # 144c5a0
  94ca8f:	e8 40 d6 60 00       	call   f5a0d4
  94ca94:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94ca9b:	48 89 42 60          	mov    QWORD PTR [rdx+0x60],rax
  94ca9f:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94caa6:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94caaa:	48 85 c0             	test   rax,rax
  94caad:	75 27                	jne    94cad6
  94caaf:	48 8d 15 ea fa af 00 	lea    rdx,[rip+0xaffaea]        # 144c5a0
  94cab6:	48 8d 35 0b fb af 00 	lea    rsi,[rip+0xaffb0b]        # 144c5c8
  94cabd:	bf 03 00 00 01       	mov    edi,0x1000003
  94cac2:	b8 00 00 00 00       	mov    eax,0x0
  94cac7:	e8 d0 37 61 00       	call   f6029c
  94cacc:	b8 00 00 00 00       	mov    eax,0x0
  94cad1:	e9 9e 0a 00 00       	jmp    94d574
  94cad6:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cadd:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cae1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cae4:	48 83 c0 28          	add    rax,0x28
  94cae8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94caeb:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94caf2:	48 8b 52 60          	mov    rdx,QWORD PTR [rdx+0x60]
  94caf6:	48 89 d7             	mov    rdi,rdx
  94caf9:	ff d0                	call   rax
  94cafb:	83 e8 01             	sub    eax,0x1
  94cafe:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  94cb01:	c7 45 e8 02 00 00 00 	mov    DWORD PTR [rbp-0x18],0x2
  94cb08:	e9 4e 0a 00 00       	jmp    94d55b
  94cb0d:	48 8d 85 10 fe ff ff 	lea    rax,[rbp-0x1f0]
  94cb14:	48 89 c7             	mov    rdi,rax
  94cb17:	e8 b8 ff bd ff       	call   52cad4
  94cb1c:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cb23:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cb27:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cb2a:	48 83 c0 30          	add    rax,0x30
  94cb2e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cb31:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cb38:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cb3c:	48 8d 95 10 fe ff ff 	lea    rdx,[rbp-0x1f0]
  94cb43:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cb46:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  94cb4d:	41 b9 20 00 00 00    	mov    r9d,0x20
  94cb53:	49 89 d0             	mov    r8,rdx
  94cb56:	48 8d 0d 8c fa af 00 	lea    rcx,[rip+0xaffa8c]        # 144c5e9
  94cb5d:	48 8d 15 86 fa af 00 	lea    rdx,[rip+0xaffa86]        # 144c5ea
  94cb64:	48 89 df             	mov    rdi,rbx
  94cb67:	ff d0                	call   rax
  94cb69:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cb70:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cb74:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cb77:	48 83 c0 48          	add    rax,0x48
  94cb7b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cb7e:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cb85:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cb89:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cb8d:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cb90:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cb96:	49 89 d0             	mov    r8,rdx
  94cb99:	b9 00 00 00 00       	mov    ecx,0x0
  94cb9e:	48 8d 15 55 fa af 00 	lea    rdx,[rip+0xaffa55]        # 144c5fa
  94cba5:	48 89 df             	mov    rdi,rbx
  94cba8:	ff d0                	call   rax
  94cbaa:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cbad:	88 85 30 fe ff ff    	mov    BYTE PTR [rbp-0x1d0],al
  94cbb3:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cbba:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cbbe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cbc1:	48 83 c0 48          	add    rax,0x48
  94cbc5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cbc8:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cbcf:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cbd3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cbd7:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cbda:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cbe0:	49 89 d0             	mov    r8,rdx
  94cbe3:	b9 00 00 00 00       	mov    ecx,0x0
  94cbe8:	48 8d 15 16 fa af 00 	lea    rdx,[rip+0xaffa16]        # 144c605
  94cbef:	48 89 df             	mov    rdi,rbx
  94cbf2:	ff d0                	call   rax
  94cbf4:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cbf7:	89 85 34 fe ff ff    	mov    DWORD PTR [rbp-0x1cc],eax
  94cbfd:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cc04:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cc08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cc0b:	48 83 c0 30          	add    rax,0x30
  94cc0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cc12:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cc19:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cc1d:	48 8d 95 10 fe ff ff 	lea    rdx,[rbp-0x1f0]
  94cc24:	48 83 c2 28          	add    rdx,0x28
  94cc28:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cc2b:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  94cc32:	41 b9 04 01 00 00    	mov    r9d,0x104
  94cc38:	49 89 d0             	mov    r8,rdx
  94cc3b:	48 8d 0d a7 f9 af 00 	lea    rcx,[rip+0xaff9a7]        # 144c5e9
  94cc42:	48 8d 15 c2 f9 af 00 	lea    rdx,[rip+0xaff9c2]        # 144c60b
  94cc49:	48 89 df             	mov    rdi,rbx
  94cc4c:	ff d0                	call   rax
  94cc4e:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cc55:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cc59:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cc5c:	48 83 c0 30          	add    rax,0x30
  94cc60:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cc63:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cc6a:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cc6e:	48 8d 95 10 fe ff ff 	lea    rdx,[rbp-0x1f0]
  94cc75:	48 81 c2 2c 01 00 00 	add    rdx,0x12c
  94cc7c:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cc7f:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  94cc86:	41 b9 20 00 00 00    	mov    r9d,0x20
  94cc8c:	49 89 d0             	mov    r8,rdx
  94cc8f:	48 8d 0d 53 f9 af 00 	lea    rcx,[rip+0xaff953]        # 144c5e9
  94cc96:	48 8d 15 75 f9 af 00 	lea    rdx,[rip+0xaff975]        # 144c612
  94cc9d:	48 89 df             	mov    rdi,rbx
  94cca0:	ff d0                	call   rax
  94cca2:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cca9:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94ccad:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ccb0:	48 83 c0 48          	add    rax,0x48
  94ccb4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ccb7:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94ccbe:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94ccc2:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94ccc6:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94ccc9:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cccf:	49 89 d0             	mov    r8,rdx
  94ccd2:	b9 01 00 00 00       	mov    ecx,0x1
  94ccd7:	48 8d 15 40 f9 af 00 	lea    rdx,[rip+0xaff940]        # 144c61e
  94ccde:	48 89 df             	mov    rdi,rbx
  94cce1:	ff d0                	call   rax
  94cce3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cce6:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  94ccec:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94ccf3:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94ccf7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ccfa:	48 83 c0 48          	add    rax,0x48
  94ccfe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cd01:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cd08:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cd0c:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cd10:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cd13:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cd19:	49 89 d0             	mov    r8,rdx
  94cd1c:	b9 00 00 00 00       	mov    ecx,0x0
  94cd21:	48 8d 15 fb f8 af 00 	lea    rdx,[rip+0xaff8fb]        # 144c623
  94cd28:	48 89 df             	mov    rdi,rbx
  94cd2b:	ff d0                	call   rax
  94cd2d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cd30:	88 85 60 ff ff ff    	mov    BYTE PTR [rbp-0xa0],al
  94cd36:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cd3d:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cd41:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cd44:	48 83 c0 48          	add    rax,0x48
  94cd48:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cd4b:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cd52:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cd56:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cd5a:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cd5d:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cd63:	49 89 d0             	mov    r8,rdx
  94cd66:	b9 00 00 00 00       	mov    ecx,0x0
  94cd6b:	48 8d 15 bb f8 af 00 	lea    rdx,[rip+0xaff8bb]        # 144c62d
  94cd72:	48 89 df             	mov    rdi,rbx
  94cd75:	ff d0                	call   rax
  94cd77:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cd7a:	88 85 61 ff ff ff    	mov    BYTE PTR [rbp-0x9f],al
  94cd80:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cd87:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cd8b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cd8e:	48 83 c0 48          	add    rax,0x48
  94cd92:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cd95:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cd9c:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cda0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cda4:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cda7:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cdad:	49 89 d0             	mov    r8,rdx
  94cdb0:	b9 00 00 00 00       	mov    ecx,0x0
  94cdb5:	48 8d 15 7e f8 af 00 	lea    rdx,[rip+0xaff87e]        # 144c63a
  94cdbc:	48 89 df             	mov    rdi,rbx
  94cdbf:	ff d0                	call   rax
  94cdc1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cdc4:	88 85 62 ff ff ff    	mov    BYTE PTR [rbp-0x9e],al
  94cdca:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cdd1:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cdd5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cdd8:	48 83 c0 48          	add    rax,0x48
  94cddc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cddf:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cde6:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cdea:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cdee:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cdf1:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cdf7:	49 89 d0             	mov    r8,rdx
  94cdfa:	b9 00 00 00 00       	mov    ecx,0x0
  94cdff:	48 8d 15 42 f8 af 00 	lea    rdx,[rip+0xaff842]        # 144c648
  94ce06:	48 89 df             	mov    rdi,rbx
  94ce09:	ff d0                	call   rax
  94ce0b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94ce0e:	66 89 85 64 ff ff ff 	mov    WORD PTR [rbp-0x9c],ax
  94ce15:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94ce1c:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94ce20:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ce23:	48 83 c0 48          	add    rax,0x48
  94ce27:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ce2a:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94ce31:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94ce35:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94ce39:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94ce3c:	41 b9 01 00 00 00    	mov    r9d,0x1
  94ce42:	49 89 d0             	mov    r8,rdx
  94ce45:	b9 00 00 00 00       	mov    ecx,0x0
  94ce4a:	48 8d 15 02 f8 af 00 	lea    rdx,[rip+0xaff802]        # 144c653
  94ce51:	48 89 df             	mov    rdi,rbx
  94ce54:	ff d0                	call   rax
  94ce56:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94ce59:	66 89 85 66 ff ff ff 	mov    WORD PTR [rbp-0x9a],ax
  94ce60:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94ce67:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94ce6b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ce6e:	48 83 c0 48          	add    rax,0x48
  94ce72:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ce75:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94ce7c:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94ce80:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94ce84:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94ce87:	41 b9 01 00 00 00    	mov    r9d,0x1
  94ce8d:	49 89 d0             	mov    r8,rdx
  94ce90:	b9 00 00 00 00       	mov    ecx,0x0
  94ce95:	48 8d 15 c1 f7 af 00 	lea    rdx,[rip+0xaff7c1]        # 144c65d
  94ce9c:	48 89 df             	mov    rdi,rbx
  94ce9f:	ff d0                	call   rax
  94cea1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cea4:	66 89 85 68 ff ff ff 	mov    WORD PTR [rbp-0x98],ax
  94ceab:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94ceb2:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94ceb6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94ceb9:	48 83 c0 48          	add    rax,0x48
  94cebd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cec0:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cec7:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cecb:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cecf:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94ced2:	41 b9 01 00 00 00    	mov    r9d,0x1
  94ced8:	49 89 d0             	mov    r8,rdx
  94cedb:	b9 01 00 00 00       	mov    ecx,0x1
  94cee0:	48 8d 15 82 f7 af 00 	lea    rdx,[rip+0xaff782]        # 144c669
  94cee7:	48 89 df             	mov    rdi,rbx
  94ceea:	ff d0                	call   rax
  94ceec:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94ceef:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  94cef5:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cefc:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cf00:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cf03:	48 83 c0 48          	add    rax,0x48
  94cf07:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cf0a:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cf11:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cf15:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cf19:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cf1c:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cf22:	49 89 d0             	mov    r8,rdx
  94cf25:	b9 02 00 00 00       	mov    ecx,0x2
  94cf2a:	48 8d 15 4a f7 af 00 	lea    rdx,[rip+0xaff74a]        # 144c67b
  94cf31:	48 89 df             	mov    rdi,rbx
  94cf34:	ff d0                	call   rax
  94cf36:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cf39:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  94cf3f:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cf46:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cf4a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cf4d:	48 83 c0 48          	add    rax,0x48
  94cf51:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cf54:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cf5b:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cf5f:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cf63:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cf66:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cf6c:	49 89 d0             	mov    r8,rdx
  94cf6f:	b9 00 00 00 00       	mov    ecx,0x0
  94cf74:	48 8d 15 12 f7 af 00 	lea    rdx,[rip+0xaff712]        # 144c68d
  94cf7b:	48 89 df             	mov    rdi,rbx
  94cf7e:	ff d0                	call   rax
  94cf80:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cf83:	66 89 85 74 ff ff ff 	mov    WORD PTR [rbp-0x8c],ax
  94cf8a:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cf91:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cf95:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cf98:	48 83 c0 48          	add    rax,0x48
  94cf9c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cf9f:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cfa6:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cfaa:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cfae:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cfb1:	41 b9 01 00 00 00    	mov    r9d,0x1
  94cfb7:	49 89 d0             	mov    r8,rdx
  94cfba:	b9 00 00 00 00       	mov    ecx,0x0
  94cfbf:	48 8d 15 de f6 af 00 	lea    rdx,[rip+0xaff6de]        # 144c6a4
  94cfc6:	48 89 df             	mov    rdi,rbx
  94cfc9:	ff d0                	call   rax
  94cfcb:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94cfce:	66 89 85 76 ff ff ff 	mov    WORD PTR [rbp-0x8a],ax
  94cfd5:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94cfdc:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94cfe0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cfe3:	48 83 c0 48          	add    rax,0x48
  94cfe7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94cfea:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94cff1:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94cff5:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94cff9:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94cffc:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d002:	49 89 d0             	mov    r8,rdx
  94d005:	b9 01 00 00 00       	mov    ecx,0x1
  94d00a:	48 8d 15 a3 f6 af 00 	lea    rdx,[rip+0xaff6a3]        # 144c6b4
  94d011:	48 89 df             	mov    rdi,rbx
  94d014:	ff d0                	call   rax
  94d016:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d019:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  94d01f:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d026:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d02a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d02d:	48 83 c0 48          	add    rax,0x48
  94d031:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d034:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d03b:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d03f:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d043:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d046:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d04c:	49 89 d0             	mov    r8,rdx
  94d04f:	b9 02 00 00 00       	mov    ecx,0x2
  94d054:	48 8d 15 68 f6 af 00 	lea    rdx,[rip+0xaff668]        # 144c6c3
  94d05b:	48 89 df             	mov    rdi,rbx
  94d05e:	ff d0                	call   rax
  94d060:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d063:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  94d069:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d070:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d074:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d077:	48 83 c0 48          	add    rax,0x48
  94d07b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d07e:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d085:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d089:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d08d:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d090:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d096:	49 89 d0             	mov    r8,rdx
  94d099:	b9 00 00 00 00       	mov    ecx,0x0
  94d09e:	48 8d 15 2d f6 af 00 	lea    rdx,[rip+0xaff62d]        # 144c6d2
  94d0a5:	48 89 df             	mov    rdi,rbx
  94d0a8:	ff d0                	call   rax
  94d0aa:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d0ad:	66 89 45 80          	mov    WORD PTR [rbp-0x80],ax
  94d0b1:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d0b8:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d0bc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d0bf:	48 83 c0 48          	add    rax,0x48
  94d0c3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d0c6:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d0cd:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d0d1:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d0d5:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d0d8:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d0de:	49 89 d0             	mov    r8,rdx
  94d0e1:	b9 00 00 00 00       	mov    ecx,0x0
  94d0e6:	48 8d 15 f9 f5 af 00 	lea    rdx,[rip+0xaff5f9]        # 144c6e6
  94d0ed:	48 89 df             	mov    rdi,rbx
  94d0f0:	ff d0                	call   rax
  94d0f2:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d0f5:	66 89 45 82          	mov    WORD PTR [rbp-0x7e],ax
  94d0f9:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d100:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d104:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d107:	48 83 c0 48          	add    rax,0x48
  94d10b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d10e:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d115:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d119:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d11d:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d120:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d126:	49 89 d0             	mov    r8,rdx
  94d129:	b9 01 00 00 00       	mov    ecx,0x1
  94d12e:	48 8d 15 be f5 af 00 	lea    rdx,[rip+0xaff5be]        # 144c6f3
  94d135:	48 89 df             	mov    rdi,rbx
  94d138:	ff d0                	call   rax
  94d13a:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d13d:	66 89 45 84          	mov    WORD PTR [rbp-0x7c],ax
  94d141:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d148:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d14c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d14f:	48 83 c0 48          	add    rax,0x48
  94d153:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d156:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d15d:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d161:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d165:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d168:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d16e:	49 89 d0             	mov    r8,rdx
  94d171:	b9 00 00 00 00       	mov    ecx,0x0
  94d176:	48 8d 15 7d f5 af 00 	lea    rdx,[rip+0xaff57d]        # 144c6fa
  94d17d:	48 89 df             	mov    rdi,rbx
  94d180:	ff d0                	call   rax
  94d182:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d185:	66 89 45 86          	mov    WORD PTR [rbp-0x7a],ax
  94d189:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d190:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d194:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d197:	48 83 c0 48          	add    rax,0x48
  94d19b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d19e:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d1a5:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d1a9:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d1ad:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d1b0:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d1b6:	49 89 d0             	mov    r8,rdx
  94d1b9:	b9 00 00 00 00       	mov    ecx,0x0
  94d1be:	48 8d 15 40 f5 af 00 	lea    rdx,[rip+0xaff540]        # 144c705
  94d1c5:	48 89 df             	mov    rdi,rbx
  94d1c8:	ff d0                	call   rax
  94d1ca:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d1cd:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  94d1d0:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d1d7:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d1db:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d1de:	48 83 c0 48          	add    rax,0x48
  94d1e2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d1e5:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d1ec:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d1f0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d1f4:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d1f7:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d1fd:	49 89 d0             	mov    r8,rdx
  94d200:	b9 00 00 00 00       	mov    ecx,0x0
  94d205:	48 8d 15 0a f5 af 00 	lea    rdx,[rip+0xaff50a]        # 144c716
  94d20c:	48 89 df             	mov    rdi,rbx
  94d20f:	ff d0                	call   rax
  94d211:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d214:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  94d217:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d21e:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d222:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d225:	48 83 c0 48          	add    rax,0x48
  94d229:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d22c:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d233:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d237:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d23b:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d23e:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d244:	49 89 d0             	mov    r8,rdx
  94d247:	b9 00 00 00 00       	mov    ecx,0x0
  94d24c:	48 8d 15 d5 f4 af 00 	lea    rdx,[rip+0xaff4d5]        # 144c728
  94d253:	48 89 df             	mov    rdi,rbx
  94d256:	ff d0                	call   rax
  94d258:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d25b:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  94d25e:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d265:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d269:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d26c:	48 83 c0 48          	add    rax,0x48
  94d270:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d273:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d27a:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d27e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  94d282:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d285:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d28b:	49 89 d0             	mov    r8,rdx
  94d28e:	b9 00 00 00 00       	mov    ecx,0x0
  94d293:	48 8d 15 a2 f4 af 00 	lea    rdx,[rip+0xaff4a2]        # 144c73c
  94d29a:	48 89 df             	mov    rdi,rbx
  94d29d:	ff d0                	call   rax
  94d29f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d2a2:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  94d2a5:	48 8d 85 10 fe ff ff 	lea    rax,[rbp-0x1f0]
  94d2ac:	48 05 78 01 00 00    	add    rax,0x178
  94d2b2:	48 89 c7             	mov    rdi,rax
  94d2b5:	e8 7a 7d ba ff       	call   4f5034
  94d2ba:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  94d2c1:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  94d2c4:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  94d2c8:	48 8d 35 82 f4 af 00 	lea    rsi,[rip+0xaff482]        # 144c751
  94d2cf:	48 89 c7             	mov    rdi,rax
  94d2d2:	b8 00 00 00 00       	mov    eax,0x0
  94d2d7:	e8 dc ec af ff       	call   44bfb8
  94d2dc:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d2e3:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d2e7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d2ea:	48 83 c0 48          	add    rax,0x48
  94d2ee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d2f1:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d2f8:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d2fc:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  94d300:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  94d304:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d307:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d30d:	49 89 c8             	mov    r8,rcx
  94d310:	b9 00 00 00 00       	mov    ecx,0x0
  94d315:	48 89 df             	mov    rdi,rbx
  94d318:	ff d0                	call   rax
  94d31a:	85 c0                	test   eax,eax
  94d31c:	0f 95 c0             	setne  al
  94d31f:	84 c0                	test   al,al
  94d321:	74 26                	je     94d349
  94d323:	48 8d 45 cc          	lea    rax,[rbp-0x34]
  94d327:	48 8d 95 10 fe ff ff 	lea    rdx,[rbp-0x1f0]
  94d32e:	48 81 c2 78 01 00 00 	add    rdx,0x178
  94d335:	48 89 c6             	mov    rsi,rax
  94d338:	48 89 d7             	mov    rdi,rdx
  94d33b:	e8 18 7d ba ff       	call   4f5058
  94d340:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  94d344:	e9 78 ff ff ff       	jmp    94d2c1
  94d349:	90                   	nop
  94d34a:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  94d351:	e9 54 01 00 00       	jmp    94d4aa
  94d356:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  94d359:	8d 50 01             	lea    edx,[rax+0x1]
  94d35c:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  94d360:	48 8d 35 f5 f3 af 00 	lea    rsi,[rip+0xaff3f5]        # 144c75c
  94d367:	48 89 c7             	mov    rdi,rax
  94d36a:	b8 00 00 00 00       	mov    eax,0x0
  94d36f:	e8 44 ec af ff       	call   44bfb8
  94d374:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d37b:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d37f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d382:	48 83 c0 48          	add    rax,0x48
  94d386:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d389:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d390:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d394:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  94d398:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  94d39c:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d39f:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d3a5:	49 89 c8             	mov    r8,rcx
  94d3a8:	b9 00 00 00 00       	mov    ecx,0x0
  94d3ad:	48 89 df             	mov    rdi,rbx
  94d3b0:	ff d0                	call   rax
  94d3b2:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  94d3b5:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d3b8:	48 63 d2             	movsxd rdx,edx
  94d3bb:	48 81 c2 c8 00 00 00 	add    rdx,0xc8
  94d3c2:	66 89 84 55 10 fe ff 	mov    WORD PTR [rbp+rdx*2-0x1f0],ax
  94d3c9:	ff
  94d3ca:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  94d3cd:	8d 50 01             	lea    edx,[rax+0x1]
  94d3d0:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  94d3d4:	48 8d 35 8c f3 af 00 	lea    rsi,[rip+0xaff38c]        # 144c767
  94d3db:	48 89 c7             	mov    rdi,rax
  94d3de:	b8 00 00 00 00       	mov    eax,0x0
  94d3e3:	e8 d0 eb af ff       	call   44bfb8
  94d3e8:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d3ef:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d3f3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d3f6:	48 83 c0 48          	add    rax,0x48
  94d3fa:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d3fd:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d404:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d408:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  94d40c:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  94d410:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d413:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d419:	49 89 c8             	mov    r8,rcx
  94d41c:	b9 00 00 00 00       	mov    ecx,0x0
  94d421:	48 89 df             	mov    rdi,rbx
  94d424:	ff d0                	call   rax
  94d426:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  94d429:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  94d42c:	48 63 d2             	movsxd rdx,edx
  94d42f:	48 81 c2 c8 00 00 00 	add    rdx,0xc8
  94d436:	66 89 84 55 18 fe ff 	mov    WORD PTR [rbp+rdx*2-0x1e8],ax
  94d43d:	ff
  94d43e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  94d441:	8d 50 01             	lea    edx,[rax+0x1]
  94d444:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  94d448:	48 8d 35 26 f3 af 00 	lea    rsi,[rip+0xaff326]        # 144c775
  94d44f:	48 89 c7             	mov    rdi,rax
  94d452:	b8 00 00 00 00       	mov    eax,0x0
  94d457:	e8 5c eb af ff       	call   44bfb8
  94d45c:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d463:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  94d467:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d46a:	48 83 c0 48          	add    rax,0x48
  94d46e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d471:	48 8b 95 08 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1f8]
  94d478:	48 8b 5a 60          	mov    rbx,QWORD PTR [rdx+0x60]
  94d47c:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  94d480:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  94d484:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  94d487:	41 b9 01 00 00 00    	mov    r9d,0x1
  94d48d:	49 89 c8             	mov    r8,rcx
  94d490:	b9 00 00 00 00       	mov    ecx,0x0
  94d495:	48 89 df             	mov    rdi,rbx
  94d498:	ff d0                	call   rax
  94d49a:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  94d49d:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  94d4a0:	48 98                	cdqe
  94d4a2:	88 54 05 b0          	mov    BYTE PTR [rbp+rax*1-0x50],dl
  94d4a6:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  94d4aa:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  94d4ae:	0f 9e c0             	setle  al
  94d4b1:	84 c0                	test   al,al
  94d4b3:	0f 85 9d fe ff ff    	jne    94d356
  94d4b9:	48 8d 85 10 fe ff ff 	lea    rax,[rbp-0x1f0]
  94d4c0:	ba 00 00 00 00       	mov    edx,0x0
  94d4c5:	48 89 c6             	mov    rsi,rax
  94d4c8:	48 8b 05 19 f5 53 01 	mov    rax,QWORD PTR [rip+0x153f519]        # 1e8c9e8
  94d4cf:	48 89 c7             	mov    rdi,rax
  94d4d2:	e8 93 5b b6 ff       	call   4b306a
  94d4d7:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  94d4da:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d4e1:	48 8d 55 c8          	lea    rdx,[rbp-0x38]
  94d4e5:	48 89 d6             	mov    rsi,rdx
  94d4e8:	48 89 c7             	mov    rdi,rax
  94d4eb:	e8 42 f6 bd ff       	call   52cb32
  94d4f0:	48 8d 95 10 fe ff ff 	lea    rdx,[rbp-0x1f0]
  94d4f7:	48 89 d6             	mov    rsi,rdx
  94d4fa:	48 89 c7             	mov    rdi,rax
  94d4fd:	e8 9c 84 00 00       	call   95599e
  94d502:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  94d509:	48 8d 50 30          	lea    rdx,[rax+0x30]
  94d50d:	48 8d 45 c8          	lea    rax,[rbp-0x38]
  94d511:	48 89 c6             	mov    rsi,rax
  94d514:	48 89 d7             	mov    rdi,rdx
  94d517:	e8 3c 77 b8 ff       	call   4d4c58
  94d51c:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  94d51f:	83 ea 01             	sub    edx,0x1
  94d522:	89 10                	mov    DWORD PTR [rax],edx
  94d524:	48 8d 85 10 fe ff ff 	lea    rax,[rbp-0x1f0]
  94d52b:	48 89 c7             	mov    rdi,rax
  94d52e:	e8 c1 f5 bd ff       	call   52caf4
  94d533:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  94d537:	eb 22                	jmp    94d55b
  94d539:	89 d3                	mov    ebx,edx
  94d53b:	49 89 c4             	mov    r12,rax
  94d53e:	48 8d 85 10 fe ff ff 	lea    rax,[rbp-0x1f0]
  94d545:	48 89 c7             	mov    rdi,rax
  94d548:	e8 a7 f5 bd ff       	call   52caf4
  94d54d:	4c 89 e0             	mov    rax,r12
  94d550:	48 63 d3             	movsxd rdx,ebx
  94d553:	48 89 c7             	mov    rdi,rax
  94d556:	e8 cd e2 af ff       	call   44b828
  94d55b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  94d55e:	83 c0 02             	add    eax,0x2
  94d561:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  94d564:	0f 9f c0             	setg   al
  94d567:	84 c0                	test   al,al
  94d569:	0f 85 9e f5 ff ff    	jne    94cb0d
  94d56f:	b8 01 00 00 00       	mov    eax,0x1
  94d574:	48 81 c4 00 02 00 00 	add    rsp,0x200
  94d57b:	5b                   	pop    rbx
  94d57c:	41 5c                	pop    r12
  94d57e:	c9                   	leave
  94d57f:	c3                   	ret
