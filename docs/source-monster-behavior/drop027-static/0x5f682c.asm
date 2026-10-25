
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005f682c:
  5f682c:	55                   	push   rbp
  5f682d:	48 89 e5             	mov    rbp,rsp
  5f6830:	41 54                	push   r12
  5f6832:	53                   	push   rbx
  5f6833:	48 83 ec 40          	sub    rsp,0x40
  5f6837:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5f683b:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5f6840:	74 0b                	je     5f684d
  5f6842:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5f6846:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5f6849:	84 c0                	test   al,al
  5f684b:	75 0a                	jne    5f6857
  5f684d:	bb 00 00 00 00       	mov    ebx,0x0
  5f6852:	e9 13 04 00 00       	jmp    5f6c6a
  5f6857:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f685b:	48 89 c7             	mov    rdi,rax
  5f685e:	e8 6f 50 e6 ff       	call   45b8d2
  5f6863:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5f6867:	ba 00 00 00 00       	mov    edx,0x0
  5f686c:	be 00 00 00 00       	mov    esi,0x0
  5f6871:	48 89 c7             	mov    rdi,rax
  5f6874:	e8 af 02 96 00       	call   f56b28
  5f6879:	48 89 c2             	mov    rdx,rax
  5f687c:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6880:	48 89 d6             	mov    rsi,rdx
  5f6883:	48 89 c7             	mov    rdi,rax
  5f6886:	e8 77 50 e6 ff       	call   45b902
  5f688b:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f688f:	48 89 c7             	mov    rdi,rax
  5f6892:	e8 9b 50 e6 ff       	call   45b932
  5f6897:	84 c0                	test   al,al
  5f6899:	0f 84 77 03 00 00    	je     5f6c16
  5f689f:	bf 30 00 00 00       	mov    edi,0x30
  5f68a4:	e8 57 e7 d5 00       	call   1355000
  5f68a9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5f68ad:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f68b1:	48 89 c7             	mov    rdi,rax
  5f68b4:	e8 91 50 e6 ff       	call   45b94a
  5f68b9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f68bc:	48 83 c2 50          	add    rdx,0x50
  5f68c0:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f68c3:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f68c7:	49 89 d0             	mov    r8,rdx
  5f68ca:	b9 00 00 00 00       	mov    ecx,0x0
  5f68cf:	48 8d 15 8a 30 da 00 	lea    rdx,[rip+0xda308a]        # 1399960
  5f68d6:	48 8d 35 89 30 da 00 	lea    rsi,[rip+0xda3089]        # 1399966
  5f68dd:	48 89 c7             	mov    rdi,rax
  5f68e0:	ff d3                	call   rbx
  5f68e2:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f68e6:	48 89 c7             	mov    rdi,rax
  5f68e9:	e8 5c 50 e6 ff       	call   45b94a
  5f68ee:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f68f1:	48 83 c2 50          	add    rdx,0x50
  5f68f5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f68f8:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f68fc:	48 83 c2 08          	add    rdx,0x8
  5f6900:	49 89 d0             	mov    r8,rdx
  5f6903:	b9 00 00 00 00       	mov    ecx,0x0
  5f6908:	48 8d 15 5c 30 da 00 	lea    rdx,[rip+0xda305c]        # 139996b
  5f690f:	48 8d 35 50 30 da 00 	lea    rsi,[rip+0xda3050]        # 1399966
  5f6916:	48 89 c7             	mov    rdi,rax
  5f6919:	ff d3                	call   rbx
  5f691b:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f691f:	48 89 c7             	mov    rdi,rax
  5f6922:	e8 23 50 e6 ff       	call   45b94a
  5f6927:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f692a:	48 83 c2 50          	add    rdx,0x50
  5f692e:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6931:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f6935:	48 83 c2 04          	add    rdx,0x4
  5f6939:	49 89 d0             	mov    r8,rdx
  5f693c:	b9 00 00 00 00       	mov    ecx,0x0
  5f6941:	48 8d 15 2d 30 da 00 	lea    rdx,[rip+0xda302d]        # 1399975
  5f6948:	48 8d 35 17 30 da 00 	lea    rsi,[rip+0xda3017]        # 1399966
  5f694f:	48 89 c7             	mov    rdi,rax
  5f6952:	ff d3                	call   rbx
  5f6954:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6958:	48 89 c7             	mov    rdi,rax
  5f695b:	e8 ea 4f e6 ff       	call   45b94a
  5f6960:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6963:	48 83 c2 50          	add    rdx,0x50
  5f6967:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f696a:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f696e:	48 83 c2 0c          	add    rdx,0xc
  5f6972:	49 89 d0             	mov    r8,rdx
  5f6975:	b9 14 00 00 00       	mov    ecx,0x14
  5f697a:	48 8d 15 fe 2f da 00 	lea    rdx,[rip+0xda2ffe]        # 139997f
  5f6981:	48 8d 35 de 2f da 00 	lea    rsi,[rip+0xda2fde]        # 1399966
  5f6988:	48 89 c7             	mov    rdi,rax
  5f698b:	ff d3                	call   rbx
  5f698d:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6991:	48 89 c7             	mov    rdi,rax
  5f6994:	e8 b1 4f e6 ff       	call   45b94a
  5f6999:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f699c:	48 83 c2 50          	add    rdx,0x50
  5f69a0:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f69a3:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f69a7:	48 83 c2 10          	add    rdx,0x10
  5f69ab:	49 89 d0             	mov    r8,rdx
  5f69ae:	b9 32 00 00 00       	mov    ecx,0x32
  5f69b3:	48 8d 15 cf 2f da 00 	lea    rdx,[rip+0xda2fcf]        # 1399989
  5f69ba:	48 8d 35 a5 2f da 00 	lea    rsi,[rip+0xda2fa5]        # 1399966
  5f69c1:	48 89 c7             	mov    rdi,rax
  5f69c4:	ff d3                	call   rbx
  5f69c6:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f69ca:	48 89 c7             	mov    rdi,rax
  5f69cd:	e8 78 4f e6 ff       	call   45b94a
  5f69d2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f69d5:	48 83 c2 50          	add    rdx,0x50
  5f69d9:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f69dc:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f69e0:	48 83 c2 14          	add    rdx,0x14
  5f69e4:	49 89 d0             	mov    r8,rdx
  5f69e7:	b9 14 00 00 00       	mov    ecx,0x14
  5f69ec:	48 8d 15 a1 2f da 00 	lea    rdx,[rip+0xda2fa1]        # 1399994
  5f69f3:	48 8d 35 6c 2f da 00 	lea    rsi,[rip+0xda2f6c]        # 1399966
  5f69fa:	48 89 c7             	mov    rdi,rax
  5f69fd:	ff d3                	call   rbx
  5f69ff:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6a03:	48 89 c7             	mov    rdi,rax
  5f6a06:	e8 3f 4f e6 ff       	call   45b94a
  5f6a0b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6a0e:	48 83 c2 50          	add    rdx,0x50
  5f6a12:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6a15:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f6a19:	48 83 c2 18          	add    rdx,0x18
  5f6a1d:	49 89 d0             	mov    r8,rdx
  5f6a20:	b9 0a 00 00 00       	mov    ecx,0xa
  5f6a25:	48 8d 15 7a 2f da 00 	lea    rdx,[rip+0xda2f7a]        # 13999a6
  5f6a2c:	48 8d 35 33 2f da 00 	lea    rsi,[rip+0xda2f33]        # 1399966
  5f6a33:	48 89 c7             	mov    rdi,rax
  5f6a36:	ff d3                	call   rbx
  5f6a38:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6a3c:	48 89 c7             	mov    rdi,rax
  5f6a3f:	e8 06 4f e6 ff       	call   45b94a
  5f6a44:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6a47:	48 83 c2 50          	add    rdx,0x50
  5f6a4b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6a4e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f6a52:	48 83 c2 20          	add    rdx,0x20
  5f6a56:	49 89 d0             	mov    r8,rdx
  5f6a59:	b9 0a 00 00 00       	mov    ecx,0xa
  5f6a5e:	48 8d 15 53 2f da 00 	lea    rdx,[rip+0xda2f53]        # 13999b8
  5f6a65:	48 8d 35 fa 2e da 00 	lea    rsi,[rip+0xda2efa]        # 1399966
  5f6a6c:	48 89 c7             	mov    rdi,rax
  5f6a6f:	ff d3                	call   rbx
  5f6a71:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6a75:	48 89 c7             	mov    rdi,rax
  5f6a78:	e8 cd 4e e6 ff       	call   45b94a
  5f6a7d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6a80:	48 83 c2 50          	add    rdx,0x50
  5f6a84:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6a87:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5f6a8b:	48 83 c2 1c          	add    rdx,0x1c
  5f6a8f:	49 89 d0             	mov    r8,rdx
  5f6a92:	b9 01 00 00 00       	mov    ecx,0x1
  5f6a97:	48 8d 15 27 2f da 00 	lea    rdx,[rip+0xda2f27]        # 13999c5
  5f6a9e:	48 8d 35 c1 2e da 00 	lea    rsi,[rip+0xda2ec1]        # 1399966
  5f6aa5:	48 89 c7             	mov    rdi,rax
  5f6aa8:	ff d3                	call   rbx
  5f6aaa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f6aae:	8b 00                	mov    eax,DWORD PTR [rax]
  5f6ab0:	85 c0                	test   eax,eax
  5f6ab2:	7f 16                	jg     5f6aca
  5f6ab4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f6ab8:	48 89 c7             	mov    rdi,rax
  5f6abb:	e8 00 d9 d5 00       	call   13543c0
  5f6ac0:	bb 00 00 00 00       	mov    ebx,0x0
  5f6ac5:	e9 94 01 00 00       	jmp    5f6c5e
  5f6aca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f6ace:	8b 00                	mov    eax,DWORD PTR [rax]
  5f6ad0:	48 98                	cdqe
  5f6ad2:	48 c1 e0 04          	shl    rax,0x4
  5f6ad6:	48 89 c7             	mov    rdi,rax
  5f6ad9:	e8 22 e5 d5 00       	call   1355000
  5f6ade:	48 89 c2             	mov    rdx,rax
  5f6ae1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f6ae5:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  5f6ae9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f6aed:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5f6af1:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5f6af5:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5f6afc:	e9 fb 00 00 00       	jmp    5f6bfc
  5f6b01:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5f6b04:	8d 50 01             	lea    edx,[rax+0x1]
  5f6b07:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  5f6b0b:	48 8d 35 c0 2e da 00 	lea    rsi,[rip+0xda2ec0]        # 13999d2
  5f6b12:	48 89 c7             	mov    rdi,rax
  5f6b15:	b8 00 00 00 00       	mov    eax,0x0
  5f6b1a:	e8 99 54 e5 ff       	call   44bfb8
  5f6b1f:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6b23:	48 89 c7             	mov    rdi,rax
  5f6b26:	e8 1f 4e e6 ff       	call   45b94a
  5f6b2b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6b2e:	48 83 c2 50          	add    rdx,0x50
  5f6b32:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6b35:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5f6b39:	48 8d 75 c0          	lea    rsi,[rbp-0x40]
  5f6b3d:	49 89 d0             	mov    r8,rdx
  5f6b40:	b9 00 00 00 00       	mov    ecx,0x0
  5f6b45:	48 8d 15 89 2e da 00 	lea    rdx,[rip+0xda2e89]        # 13999d5
  5f6b4c:	48 89 c7             	mov    rdi,rax
  5f6b4f:	ff d3                	call   rbx
  5f6b51:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6b55:	48 89 c7             	mov    rdi,rax
  5f6b58:	e8 ed 4d e6 ff       	call   45b94a
  5f6b5d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6b60:	48 83 c2 50          	add    rdx,0x50
  5f6b64:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6b67:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5f6b6b:	48 83 c2 04          	add    rdx,0x4
  5f6b6f:	48 8d 75 c0          	lea    rsi,[rbp-0x40]
  5f6b73:	49 89 d0             	mov    r8,rdx
  5f6b76:	b9 00 00 00 00       	mov    ecx,0x0
  5f6b7b:	48 8d 15 59 2e da 00 	lea    rdx,[rip+0xda2e59]        # 13999db
  5f6b82:	48 89 c7             	mov    rdi,rax
  5f6b85:	ff d3                	call   rbx
  5f6b87:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6b8b:	48 89 c7             	mov    rdi,rax
  5f6b8e:	e8 b7 4d e6 ff       	call   45b94a
  5f6b93:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6b96:	48 83 c2 50          	add    rdx,0x50
  5f6b9a:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6b9d:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5f6ba1:	48 83 c2 08          	add    rdx,0x8
  5f6ba5:	48 8d 75 c0          	lea    rsi,[rbp-0x40]
  5f6ba9:	49 89 d0             	mov    r8,rdx
  5f6bac:	b9 00 00 00 00       	mov    ecx,0x0
  5f6bb1:	48 8d 15 2a 2e da 00 	lea    rdx,[rip+0xda2e2a]        # 13999e2
  5f6bb8:	48 89 c7             	mov    rdi,rax
  5f6bbb:	ff d3                	call   rbx
  5f6bbd:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6bc1:	48 89 c7             	mov    rdi,rax
  5f6bc4:	e8 81 4d e6 ff       	call   45b94a
  5f6bc9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6bcc:	48 83 c2 50          	add    rdx,0x50
  5f6bd0:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6bd3:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5f6bd7:	48 83 c2 0c          	add    rdx,0xc
  5f6bdb:	48 8d 75 c0          	lea    rsi,[rbp-0x40]
  5f6bdf:	49 89 d0             	mov    r8,rdx
  5f6be2:	b9 00 00 00 00       	mov    ecx,0x0
  5f6be7:	48 8d 15 ff 2d da 00 	lea    rdx,[rip+0xda2dff]        # 13999ed
  5f6bee:	48 89 c7             	mov    rdi,rax
  5f6bf1:	ff d3                	call   rbx
  5f6bf3:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  5f6bf7:	48 83 45 e0 10       	add    QWORD PTR [rbp-0x20],0x10
  5f6bfc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f6c00:	8b 00                	mov    eax,DWORD PTR [rax]
  5f6c02:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5f6c05:	0f 9f c0             	setg   al
  5f6c08:	84 c0                	test   al,al
  5f6c0a:	0f 85 f1 fe ff ff    	jne    5f6b01
  5f6c10:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  5f6c14:	eb 48                	jmp    5f6c5e
  5f6c16:	48 8b 05 a3 65 89 01 	mov    rax,QWORD PTR [rip+0x18965a3]        # 1e8d1c0
  5f6c1d:	48 8d 80 00 18 03 00 	lea    rax,[rax+0x31800]
  5f6c24:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5f6c28:	48 89 d6             	mov    rsi,rdx
  5f6c2b:	48 89 c7             	mov    rdi,rax
  5f6c2e:	b8 00 00 00 00       	mov    eax,0x0
  5f6c33:	e8 30 42 e5 ff       	call   44ae68
  5f6c38:	bb 00 00 00 00       	mov    ebx,0x0
  5f6c3d:	eb 1f                	jmp    5f6c5e
  5f6c3f:	89 d3                	mov    ebx,edx
  5f6c41:	49 89 c4             	mov    r12,rax
  5f6c44:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6c48:	48 89 c7             	mov    rdi,rax
  5f6c4b:	e8 98 4c e6 ff       	call   45b8e8
  5f6c50:	4c 89 e0             	mov    rax,r12
  5f6c53:	48 63 d3             	movsxd rdx,ebx
  5f6c56:	48 89 c7             	mov    rdi,rax
  5f6c59:	e8 ca 4b e5 ff       	call   44b828
  5f6c5e:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5f6c62:	48 89 c7             	mov    rdi,rax
  5f6c65:	e8 7e 4c e6 ff       	call   45b8e8
  5f6c6a:	48 89 d8             	mov    rax,rbx
  5f6c6d:	48 83 c4 40          	add    rsp,0x40
  5f6c71:	5b                   	pop    rbx
  5f6c72:	41 5c                	pop    r12
  5f6c74:	c9                   	leave
  5f6c75:	c3                   	ret
