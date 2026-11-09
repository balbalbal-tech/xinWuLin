Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  695770:	55                   	push   rbp
  695771:	48 89 e5             	mov    rbp,rsp
  695774:	53                   	push   rbx
  695775:	48 83 ec 38          	sub    rsp,0x38
  695779:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  69577d:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  695780:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695783:	85 c0                	test   eax,eax
  695785:	0f 8e be 03 00 00    	jle    695b49
  69578b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  69578f:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695793:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695796:	48 63 d0             	movsxd rdx,eax
  695799:	48 89 d0             	mov    rax,rdx
  69579c:	48 c1 e0 03          	shl    rax,0x3
  6957a0:	48 01 d0             	add    rax,rdx
  6957a3:	48 c1 e0 05          	shl    rax,0x5
  6957a7:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6957ab:	8b 50 2c             	mov    edx,DWORD PTR [rax+0x2c]
  6957ae:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6957b1:	39 c2                	cmp    edx,eax
  6957b3:	0f 85 93 03 00 00    	jne    695b4c
  6957b9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6957bd:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  6957c1:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6957c4:	48 63 d0             	movsxd rdx,eax
  6957c7:	48 89 d0             	mov    rax,rdx
  6957ca:	48 c1 e0 03          	shl    rax,0x3
  6957ce:	48 01 d0             	add    rax,rdx
  6957d1:	48 c1 e0 05          	shl    rax,0x5
  6957d5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6957d9:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6957dc:	85 c0                	test   eax,eax
  6957de:	0f 88 a8 00 00 00    	js     69588c
  6957e4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6957e8:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  6957ec:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6957ef:	48 63 d0             	movsxd rdx,eax
  6957f2:	48 89 d0             	mov    rax,rdx
  6957f5:	48 c1 e0 03          	shl    rax,0x3
  6957f9:	48 01 d0             	add    rax,rdx
  6957fc:	48 c1 e0 05          	shl    rax,0x5
  695800:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695804:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  69580a:	85 c0                	test   eax,eax
  69580c:	78 7e                	js     69588c
  69580e:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  695811:	48 8b 05 50 87 7f 01 	mov    rax,QWORD PTR [rip+0x17f8750]        # 1e8df68
  695818:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  69581b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  69581f:	48 8b 70 78          	mov    rsi,QWORD PTR [rax+0x78]
  695823:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695826:	48 63 d0             	movsxd rdx,eax
  695829:	48 89 d0             	mov    rax,rdx
  69582c:	48 c1 e0 03          	shl    rax,0x3
  695830:	48 01 d0             	add    rax,rdx
  695833:	48 c1 e0 05          	shl    rax,0x5
  695837:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  69583b:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  69583e:	48 98                	cdqe
  695840:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  695847:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69584b:	48 8b 58 18          	mov    rbx,QWORD PTR [rax+0x18]
  69584f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695853:	48 8b 70 78          	mov    rsi,QWORD PTR [rax+0x78]
  695857:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  69585a:	48 63 d0             	movsxd rdx,eax
  69585d:	48 89 d0             	mov    rax,rdx
  695860:	48 c1 e0 03          	shl    rax,0x3
  695864:	48 01 d0             	add    rax,rdx
  695867:	48 c1 e0 05          	shl    rax,0x5
  69586b:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  69586f:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  695875:	48 98                	cdqe
  695877:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  69587e:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  695882:	89 ce                	mov    esi,ecx
  695884:	48 89 c7             	mov    rdi,rax
  695887:	e8 c6 99 03 00       	call   6cf252
  69588c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695890:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695894:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695897:	48 63 d0             	movsxd rdx,eax
  69589a:	48 89 d0             	mov    rax,rdx
  69589d:	48 c1 e0 03          	shl    rax,0x3
  6958a1:	48 01 d0             	add    rax,rdx
  6958a4:	48 c1 e0 05          	shl    rax,0x5
  6958a8:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6958ac:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6958af:	89 c6                	mov    esi,eax
  6958b1:	48 8b 05 48 3d 7f 01 	mov    rax,QWORD PTR [rip+0x17f3d48]        # 1e89600
  6958b8:	48 89 c7             	mov    rdi,rax
  6958bb:	e8 60 61 00 00       	call   69ba20
  6958c0:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6958c3:	83 f8 01             	cmp    eax,0x1
  6958c6:	0f 94 c0             	sete   al
  6958c9:	84 c0                	test   al,al
  6958cb:	0f 84 31 01 00 00    	je     695a02
  6958d1:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6958d4:	89 c6                	mov    esi,eax
  6958d6:	48 8b 05 0b 71 7f 01 	mov    rax,QWORD PTR [rip+0x17f710b]        # 1e8c9e8
  6958dd:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6958e4:	e8 2f 59 fb ff       	call   64b218
  6958e9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6958ed:	48 8d 50 40          	lea    rdx,[rax+0x40]
  6958f1:	48 8d 45 c4          	lea    rax,[rbp-0x3c]
  6958f5:	48 89 c6             	mov    rsi,rax
  6958f8:	48 89 d7             	mov    rdi,rdx
  6958fb:	e8 9a 37 fc ff       	call   65909a
  695900:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  695904:	48 83 c2 10          	add    rdx,0x10
  695908:	48 89 c6             	mov    rsi,rax
  69590b:	48 89 d7             	mov    rdi,rdx
  69590e:	e8 2d f4 e3 ff       	call   4d4d40
  695913:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  695917:	48 83 c2 10          	add    rdx,0x10
  69591b:	48 89 c6             	mov    rsi,rax
  69591e:	48 89 d7             	mov    rdi,rdx
  695921:	e8 08 62 00 00       	call   69bb2e
  695926:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  69592a:	48 8d 50 40          	lea    rdx,[rax+0x40]
  69592e:	48 8d 45 c4          	lea    rax,[rbp-0x3c]
  695932:	48 89 c6             	mov    rsi,rax
  695935:	48 89 d7             	mov    rdi,rdx
  695938:	e8 17 62 00 00       	call   69bb54
  69593d:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  695941:	48 83 c2 40          	add    rdx,0x40
  695945:	48 89 c6             	mov    rsi,rax
  695948:	48 89 d7             	mov    rdi,rdx
  69594b:	e8 2a 62 00 00       	call   69bb7a
  695950:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695954:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695958:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  69595b:	48 63 d0             	movsxd rdx,eax
  69595e:	48 89 d0             	mov    rax,rdx
  695961:	48 c1 e0 03          	shl    rax,0x3
  695965:	48 01 d0             	add    rax,rdx
  695968:	48 c1 e0 05          	shl    rax,0x5
  69596c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695970:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  695973:	48 8b 05 4e 8b 7f 01 	mov    rax,QWORD PTR [rip+0x17f8b4e]        # 1e8e4c8
  69597a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  695981:	89 d6                	mov    esi,edx
  695983:	48 89 c7             	mov    rdi,rax
  695986:	e8 a3 5a e2 ff       	call   4bb42e
  69598b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  69598f:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  695994:	74 6c                	je     695a02
  695996:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695999:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  69599d:	48 81 c2 d8 14 00 00 	add    rdx,0x14d8
  6959a4:	89 c6                	mov    esi,eax
  6959a6:	48 89 d7             	mov    rdi,rdx
  6959a9:	e8 80 f8 01 00       	call   6b522e
  6959ae:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6959b2:	48 89 c7             	mov    rdi,rax
  6959b5:	e8 da a1 f6 ff       	call   5ffb94
  6959ba:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6959be:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6959c3:	74 3d                	je     695a02
  6959c5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6959c9:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  6959cd:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6959d0:	48 63 d0             	movsxd rdx,eax
  6959d3:	48 89 d0             	mov    rax,rdx
  6959d6:	48 c1 e0 03          	shl    rax,0x3
  6959da:	48 01 d0             	add    rax,rdx
  6959dd:	48 c1 e0 05          	shl    rax,0x5
  6959e1:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6959e5:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  6959e8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6959ec:	48 89 c6             	mov    rsi,rax
  6959ef:	48 8b 05 f2 6f 7f 01 	mov    rax,QWORD PTR [rip+0x17f6ff2]        # 1e8c9e8
  6959f6:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6959fd:	e8 6e 59 fb ff       	call   64b370
  695a02:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695a06:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695a0a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695a0d:	48 63 d0             	movsxd rdx,eax
  695a10:	48 89 d0             	mov    rax,rdx
  695a13:	48 c1 e0 03          	shl    rax,0x3
  695a17:	48 01 d0             	add    rax,rdx
  695a1a:	48 c1 e0 05          	shl    rax,0x5
  695a1e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695a22:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  695a26:	48 85 c0             	test   rax,rax
  695a29:	74 7c                	je     695aa7
  695a2b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695a2e:	48 63 d0             	movsxd rdx,eax
  695a31:	48 89 d0             	mov    rax,rdx
  695a34:	48 c1 e0 03          	shl    rax,0x3
  695a38:	48 01 d0             	add    rax,rdx
  695a3b:	48 c1 e0 05          	shl    rax,0x5
  695a3f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695a43:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695a47:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695a4a:	48 63 d0             	movsxd rdx,eax
  695a4d:	48 89 d0             	mov    rax,rdx
  695a50:	48 c1 e0 03          	shl    rax,0x3
  695a54:	48 01 d0             	add    rax,rdx
  695a57:	48 c1 e0 05          	shl    rax,0x5
  695a5b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695a5f:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  695a63:	48 8b 00             	mov    rax,QWORD PTR [rax]
  695a66:	48 83 c0 10          	add    rax,0x10
  695a6a:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  695a6d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695a71:	48 8b 58 78          	mov    rbx,QWORD PTR [rax+0x78]
  695a75:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695a78:	48 63 d0             	movsxd rdx,eax
  695a7b:	48 89 d0             	mov    rax,rdx
  695a7e:	48 c1 e0 03          	shl    rax,0x3
  695a82:	48 01 d0             	add    rax,rdx
  695a85:	48 c1 e0 05          	shl    rax,0x5
  695a89:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  695a8d:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  695a91:	be 04 00 00 00       	mov    esi,0x4
  695a96:	48 89 c7             	mov    rdi,rax
  695a99:	ff d1                	call   rcx
  695a9b:	83 f8 1c             	cmp    eax,0x1c
  695a9e:	75 07                	jne    695aa7
  695aa0:	b8 01 00 00 00       	mov    eax,0x1
  695aa5:	eb 05                	jmp    695aac
  695aa7:	b8 00 00 00 00       	mov    eax,0x0
  695aac:	84 c0                	test   al,al
  695aae:	74 5e                	je     695b0e
  695ab0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695ab4:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695ab8:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695abb:	48 63 d0             	movsxd rdx,eax
  695abe:	48 89 d0             	mov    rax,rdx
  695ac1:	48 c1 e0 03          	shl    rax,0x3
  695ac5:	48 01 d0             	add    rax,rdx
  695ac8:	48 c1 e0 05          	shl    rax,0x5
  695acc:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695ad0:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  695ad3:	48 8b 05 ee 89 7f 01 	mov    rax,QWORD PTR [rip+0x17f89ee]        # 1e8e4c8
  695ada:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  695ae1:	89 d6                	mov    esi,edx
  695ae3:	48 89 c7             	mov    rdi,rax
  695ae6:	e8 43 59 e2 ff       	call   4bb42e
  695aeb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  695aef:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  695af4:	74 18                	je     695b0e
  695af6:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695af9:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  695afd:	48 81 c2 d8 14 00 00 	add    rdx,0x14d8
  695b04:	89 c6                	mov    esi,eax
  695b06:	48 89 d7             	mov    rdi,rdx
  695b09:	e8 d4 fa 01 00       	call   6b55e2
  695b0e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695b12:	48 8b 48 78          	mov    rcx,QWORD PTR [rax+0x78]
  695b16:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  695b19:	48 63 d0             	movsxd rdx,eax
  695b1c:	48 89 d0             	mov    rax,rdx
  695b1f:	48 c1 e0 03          	shl    rax,0x3
  695b23:	48 01 d0             	add    rax,rdx
  695b26:	48 c1 e0 05          	shl    rax,0x5
  695b2a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  695b2e:	48 89 c7             	mov    rdi,rax
  695b31:	e8 3a db 78 00       	call   e23670
  695b36:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  695b39:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  695b3d:	89 d6                	mov    esi,edx
  695b3f:	48 89 c7             	mov    rdi,rax
  695b42:	e8 47 b5 8c 00       	call   f6108e
  695b47:	eb 04                	jmp    695b4d
  695b49:	90                   	nop
  695b4a:	eb 01                	jmp    695b4d
  695b4c:	90                   	nop
  695b4d:	48 83 c4 38          	add    rsp,0x38
  695b51:	5b                   	pop    rbx
  695b52:	c9                   	leave
  695b53:	c3                   	ret
